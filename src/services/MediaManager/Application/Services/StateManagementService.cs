using System.Security.Cryptography;
using System.Text;
using Application.Interfaces;
using Application.Services.Redis;

namespace Application.Services;

public class StateManagementService : IStateManagementService
{
    private readonly IRedisService _redisService;
    private readonly IDockerSwarmService _dockerSwarmService;
    private readonly IPrometheusService _prometheusService;
    private readonly IMediamtxService _mediamtxService;
    private readonly IGatewayService _gatewayService;

    public string LoadBalancingPolicy = "MediamtxLoadbalancingPolicy";
    public bool isFailoverEnabled = true;

    public StateManagementService(
        IRedisService redisService, IDockerSwarmService dockerSwarmService,
        IPrometheusService prometheusService, IMediamtxService mediamtxService,
        IGatewayService gatewayService)
    {
        _redisService = redisService;
        _dockerSwarmService = dockerSwarmService;
        _prometheusService = prometheusService;
        _mediamtxService = mediamtxService;
        _gatewayService = gatewayService;
    }

    private void UpdateGatewayConfiguration(List<DTOs.Task> mediamtxTasks, List<DTOs.Node> nodes)
    {
        Console.WriteLine("inside update gateway config");
        foreach (var mediamtxTask in mediamtxTasks)
        {
            Console.WriteLine(mediamtxTask.NodeId);
            var taskNode = nodes.FirstOrDefault(n => n.Id == mediamtxTask.NodeId) ?? throw new Exception("No Task Node found!");
            _gatewayService.AddDestinationToMediamtxRoute(taskNode.Id, $"http://{taskNode.Address}:8888", $"http://{taskNode.Address}:9998", LoadBalancingPolicy);
        }
    }

    private async Task UpdateOptimalState(List<DTOs.Task> mediamtxTasks, List<DTOs.Node> nodes)
    {
        var allPaths = await _redisService.GetAllKeysFromNamespaceAsync(RedisConfiguration.NAMESPACE_MEDIAMTX);

        foreach (var path in allPaths)
        {
            var destinationNode = await _redisService.StringGetAsync(RedisService.PrependNamespace(path, RedisConfiguration.NAMESPACE_GATEWAY));

            if(nodes.FirstOrDefault(n => n.Id == destinationNode) != null)
            {
                Console.WriteLine($" Path {path}  Already has destination {destinationNode}");
                continue;
            }

            var optimalTask = await _prometheusService.GetOptimalInstance(mediamtxTasks);

            var source = await _redisService.StringGetAsync(path) ?? throw new Exception("Source not found for path");

            var mediamtxbaseUrl = MediamtxService.GetMediamtxApiBaseUrl(nodes, optimalTask.NodeId);

            var pathWithoutNamespace = RedisService.GetPathFromNamespace(path);

            await _mediamtxService.AddPathAsync(pathWithoutNamespace, source, mediamtxbaseUrl);

            await _redisService.SetAsync(
                RedisService.PrependNamespace(pathWithoutNamespace, RedisConfiguration.NAMESPACE_GATEWAY),
                optimalTask.NodeId
            );

            if (isFailoverEnabled && mediamtxTasks.Count > 1)
            {
                await ConfigureFailover(pathWithoutNamespace, source, mediamtxTasks.Where(t => t.NodeId != optimalTask.NodeId).ToList(), nodes);
            }
        }
    }

    public async Task InitializeState()
    {
        var activeNodes = await _dockerSwarmService.GetAllActiveNodesAsync();

        string mediamtxServiceId = await _dockerSwarmService.GetMediamMtxServiceId() ?? throw new Exception("Mediamtx Service not found!");

        var mediamtxTasks = await _dockerSwarmService.GetTasksByServiceAsync(mediamtxServiceId);

        if (mediamtxTasks.Count == 0)
        {
            throw new Exception("No Mediamtx Tasks found");
        }

        UpdateGatewayConfiguration(mediamtxTasks, activeNodes);

        await UpdateOptimalState(mediamtxTasks, activeNodes);
    }

    public async Task<string> AddStream(string rtspUrl)
    {
        string newPath = GetRtspHash(rtspUrl, 10);

        var activeNodes = await _dockerSwarmService.GetAllActiveNodesAsync();

        string mediamtxServiceId = await _dockerSwarmService.GetMediamMtxServiceId() ?? throw new Exception("Mediamtx Service not found!");

        var mediamtxTasks = await _dockerSwarmService.GetTasksByServiceAsync(mediamtxServiceId);

        var optimalTask = await _prometheusService.GetOptimalInstance(mediamtxTasks);

        await _redisService.SetAsync(RedisService.PrependNamespace(newPath, RedisConfiguration.NAMESPACE_MEDIAMTX), rtspUrl);

        var mediamtxbaseUrl = MediamtxService.GetMediamtxApiBaseUrl(activeNodes, optimalTask.NodeId);

        await _mediamtxService.AddPathAsync(newPath, rtspUrl, mediamtxbaseUrl);

        await _redisService.SetAsync(
            RedisService.PrependNamespace(newPath, RedisConfiguration.NAMESPACE_GATEWAY),
            optimalTask.NodeId
        );

        return $"http://localhost:5092/{newPath}";
    }

    public async Task ConfigureFailover(string path, string source, List<DTOs.Task> mediamtxTasks, List<DTOs.Node> nodes)
    {
        var optimalFailover = await _prometheusService.GetOptimalInstance(mediamtxTasks);
        var mediamtxbaseUrl = MediamtxService.GetMediamtxApiBaseUrl(nodes, optimalFailover.NodeId);
        await _mediamtxService.AddPathAsync(path, source, mediamtxbaseUrl);
        
        await _redisService.SetAsync(
            RedisService.PrependNamespace(path, RedisConfiguration.NAMESPACE_FAILOVER),
            optimalFailover.NodeId
        );
    }



    private static string GetRtspHash(string input, int length)
    {
        // Step 1: Hash the input using SHA256
        using var sha256 = SHA256.Create();
        byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

        // Step 2: Convert hash bytes to a Base64 or Hex string
        string base64Hash = Convert.ToBase64String(hashBytes);

        // Step 3: Remove non-alphanumeric characters and truncate to desired length
        string alphanumericHash = new string(base64Hash.Where(char.IsLetterOrDigit).ToArray());

        // Ensure the string is at least as long as the required length
        if (alphanumericHash.Length < length)
        {
            throw new ArgumentException($"Cannot generate a string of length {length} from the input.");
        }

        return alphanumericHash.Substring(0, length);
    }

}
