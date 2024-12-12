using System;
using Application.Interfaces;
using Yarp.ReverseProxy.Configuration;

namespace Application.Services;

public class GatewayService : IGatewayService
{
    private readonly InMemoryConfigProvider _configProvider;

    public string MediamtxClusterId = "mediamtx";

    public GatewayService(InMemoryConfigProvider inMemoryConfigProvider)
    {
        _configProvider = inMemoryConfigProvider;
    }

    public void AddDestinationToMediamtxRoute(string destinationId, string destinationAddress, string LoadBalancingPolicy)
    {
        var currentConfig = _configProvider.GetConfig();

        var cluster = currentConfig.Clusters.FirstOrDefault(c => c.ClusterId == MediamtxClusterId) ?? throw new Exception("Cluster Id not found in");

        var updatedDestinations = new Dictionary<string, DestinationConfig>(cluster.Destinations ?? new Dictionary<string, DestinationConfig>())
        {
            [destinationId] = new DestinationConfig { Address = destinationAddress }
        };

        Console.WriteLine("udpate cluster");

        var updatedCluster = cluster with { Destinations = updatedDestinations, LoadBalancingPolicy=LoadBalancingPolicy };

        _configProvider.Update(
            currentConfig.Routes,
            currentConfig.Clusters.Select(c => c.ClusterId == MediamtxClusterId ? updatedCluster : c).ToArray()
        );


        Console.WriteLine("cluster updated");
    }

}
