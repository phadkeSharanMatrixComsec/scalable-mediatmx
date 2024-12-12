using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Yarp.ReverseProxy.LoadBalancing;
using Yarp.ReverseProxy.Model;

namespace Application.Services.Proxies;

public class MediamtxLoadbalancingPolicy : ILoadBalancingPolicy
{
    public string Name => "MediamtxLoadbalancingPolicy";

    private IRedisService _redisService;

    public MediamtxLoadbalancingPolicy(IRedisService redisService)
    {
        _redisService = redisService;
    }

    public DestinationState? PickDestination(HttpContext context, ClusterState cluster, IReadOnlyList<DestinationState> availableDestinations)
    {
        var path = context.Request.Path;

        string result = path.ToString().Split('/')[1];

        var destination = _redisService.Get<string>($"gateway-{result}");

        Console.WriteLine("remaining");
        Console.WriteLine(result);
        Console.WriteLine("dest");
        Console.WriteLine(destination);


        return availableDestinations.FirstOrDefault(ds => ds.DestinationId == destination);
    }
}
