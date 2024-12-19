using Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.Model;

namespace Application.Services.Proxies;

public class MediamtxHealthCheckPolicy : IActiveHealthCheckPolicy
{
    private readonly IDestinationHealthUpdater _healthUpdater;
    private readonly IServiceProvider _serviceProvider;
    public string Name => "MediamtxHealthCheckPolicy";

    public MediamtxHealthCheckPolicy(IDestinationHealthUpdater healthUpdater, IServiceProvider serviceProvider)
    {
        _healthUpdater = healthUpdater;
        _serviceProvider = serviceProvider;
    }

    public async void ProbingCompleted(ClusterState cluster, IReadOnlyList<DestinationProbingResult> probingResults)
    {
        if (probingResults.Count == 0)
        {
            return;
        }

        var activeProbingResults = probingResults.Where(pr => pr.Destination.Health.Active != DestinationHealth.Unhealthy).ToList();

        var newHealthStates = new NewActiveDestinationHealth[activeProbingResults.Count];

        for (var i = 0; i < activeProbingResults.Count; i++)
        {
            var response = activeProbingResults[i].Response;
            
            DestinationHealth newHealth;

            if(response is not null && response.IsSuccessStatusCode)
            {
                newHealth = DestinationHealth.Healthy;
            }

            else
            {
                newHealth = DestinationHealth.Unhealthy;
                using var scope = _serviceProvider.CreateScope();
                var failoverService = scope.ServiceProvider.GetRequiredService<IFailoverService>();
                await failoverService.HandleFailover(activeProbingResults[i].Destination.DestinationId);
                // cluster.Destinations.TryRemove(activeProbingResults[i].Destination.DestinationId, out _);

            }

            newHealthStates[i] = new NewActiveDestinationHealth(activeProbingResults[i].Destination, newHealth);
        }

        _healthUpdater.SetActive(cluster, newHealthStates);

    }
}
