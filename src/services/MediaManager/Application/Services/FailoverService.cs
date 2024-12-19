using Application.Interfaces;
using Application.Services.Redis;

namespace Application.Services;

public class FailoverService : IFailoverService
{
    private readonly IMediamtxService _mediamtxService;
    private readonly IRedisService _redisService;
    private readonly IPrometheusService _prometheusService;
    private readonly IDockerSwarmService _dockerSwarmService;

    public FailoverService(IMediamtxService mediamtxService, IRedisService redisService, 
        IPrometheusService prometheusService, IDockerSwarmService dockerSwarmService)
    {
        _mediamtxService = mediamtxService;
        _redisService = redisService;
        _prometheusService = prometheusService;
        _dockerSwarmService = dockerSwarmService;
    }

    // 1 -> N failover  
    public async Task HandleFailover(string failedDestinationId)
    {
        var nodes = await _dockerSwarmService.GetAllActiveNodesAsync();
        string mediamtxServiceId = await _dockerSwarmService.GetMediamMtxServiceId() ?? throw new Exception("Mediamtx Service not found!");
        var mediamtxTasks = await _dockerSwarmService.GetTasksByServiceAsync(mediamtxServiceId);

        mediamtxTasks = mediamtxTasks.Where(t => t.NodeId != failedDestinationId).ToList();

        var paths = _redisService.GetAllKeysFromNamespace(RedisConfiguration.NAMESPACE_GATEWAY);

        List<string> failedPaths = [];

        foreach (var path in paths)
        {
            var rawPath = RedisService.GetPathFromNamespace(path);

            var destinationId = await _redisService.StringGetAsync(RedisService.PrependNamespace(rawPath, RedisConfiguration.NAMESPACE_GATEWAY));

            if (destinationId == failedDestinationId)
            {
                failedPaths.Add(rawPath);
            }
        }

        foreach (var path in failedPaths)
        {
            var optimalTask = await _prometheusService.GetOptimalInstance(mediamtxTasks);

            var source = await _redisService.StringGetAsync(RedisService.PrependNamespace(path, RedisConfiguration.NAMESPACE_MEDIAMTX)) ?? throw new Exception("Source not found for path");

            var mediamtxbaseUrl = MediamtxService.GetMediamtxApiBaseUrl(nodes, optimalTask.NodeId);

            await _mediamtxService.AddPathAsync(path, source, mediamtxbaseUrl);

            await _redisService.SetAsync(
                RedisService.PrependNamespace(path, RedisConfiguration.NAMESPACE_GATEWAY),
                optimalTask.NodeId
            );
        }

    }

}
