using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Yarp.ReverseProxy.LoadBalancing;
using Yarp.ReverseProxy.Model;

namespace Application.Services.Proxies;

public class MediamtxLoadbalancingPolicy : ILoadBalancingPolicy
{
    public string Name => "MediamtxLoadbalancingPolicy";

    private IRedisService _redisService;
    private readonly IMemoryCache _memoryCache;

    public MediamtxLoadbalancingPolicy(IRedisService redisService, IMemoryCache memoryCache)
    {
        _redisService = redisService;
        _memoryCache = memoryCache;
    }

    public DestinationState? PickDestination(HttpContext context, ClusterState cluster, IReadOnlyList<DestinationState> availableDestinations)
    {
        var path = context.Request.Path;

        string result = path.ToString().Split('/')[1];

        Console.WriteLine($"path {path}");

        if (_memoryCache.TryGetValue(result, out string? cachedDestinationId))
        {
            Console.WriteLine("Cache Hit");
            return availableDestinations.FirstOrDefault(ds => ds.DestinationId == cachedDestinationId);
        }

        else
        {
            Console.WriteLine("Cache Miss");
            var destination = _redisService.Get<string>($"gateway:{result}");

            _memoryCache.Set(result, destination, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30) // Adjust TTL as needed
            });

            return availableDestinations.FirstOrDefault(ds => ds.DestinationId == destination);
        }

    }
}
