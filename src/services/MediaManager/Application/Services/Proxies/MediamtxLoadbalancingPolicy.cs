using Application.Interfaces;
using Application.Services.Redis;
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
            var destinationId = _redisService.Get<string>(RedisService.PrependNamespace(result, RedisConfiguration.NAMESPACE_GATEWAY));

            var destination = availableDestinations.FirstOrDefault(ds => ds.DestinationId == destinationId);

            // if (destination == null)
            // {
            //     //Failover case
            //     var failoverDestinationId = _redisService.Get<string>(RedisService.PrependNamespace(result, RedisConfiguration.NAMESPACE_FAILOVER));

            //     if (failoverDestinationId == null)
            //     {
            //         return null;
            //     }

            //     _redisService.Set(RedisService.PrependNamespace(result, RedisConfiguration.NAMESPACE_GATEWAY), failoverDestinationId);

            //     return availableDestinations.FirstOrDefault(ds => ds.DestinationId == failoverDestinationId);
            // }

            _memoryCache.Set(result, destinationId, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(2) // Adjust TTL as needed
            });

            return destination;

        }

    }
}
