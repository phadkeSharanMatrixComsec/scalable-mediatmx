using Application.Interfaces;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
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

    public void AddDestinationToMediamtxRoute(string destinationId, string destinationAddress, string healthAddress, string LoadBalancingPolicy)
    {
        var currentConfig = _configProvider.GetConfig();

        var cluster = currentConfig.Clusters.FirstOrDefault(c => c.ClusterId == MediamtxClusterId) ?? throw new Exception("Cluster Id not found in");

        var updatedDestinations = new Dictionary<string, DestinationConfig>(cluster.Destinations ?? new Dictionary<string, DestinationConfig>())
        {
            [destinationId] = new DestinationConfig { Address = destinationAddress, Health=healthAddress }
        };

        Console.WriteLine("udpate cluster");

        var updatedHealthCheck = new HealthCheckConfig
        {
            Active = new ActiveHealthCheckConfig
            {
                Enabled = true,
                Interval = TimeSpan.FromSeconds(1), // Health check interval
                Timeout = TimeSpan.FromSeconds(2),  // Timeout for each health check
                Path = "/metrics"                    // Health endpoint path
            }
        };

        var updatedCluster = cluster with { Destinations = updatedDestinations, LoadBalancingPolicy = LoadBalancingPolicy, HealthCheck = updatedHealthCheck };

        _configProvider.Update(
            currentConfig.Routes,
            currentConfig.Clusters.Select(c => c.ClusterId == MediamtxClusterId ? updatedCluster : c).ToArray()
        );


        Console.WriteLine("cluster updated");
    }

}
