using Application.Interfaces;
using Docker.DotNet;
using Docker.DotNet.Models;

namespace Application.Services;

public class DockerSwarmService : IDockerSwarmService
{
    private readonly DockerClient _dockerClient;

    public DockerSwarmService()
    {
        // Initialize Docker client 
        // Note: In a real-world scenario, you might want to inject this or use configuration
        _dockerClient = new DockerClientConfiguration(new Uri("unix:///var/run/docker.sock"))
            .CreateClient();
    }

    public async Task<IEnumerable<SwarmService>> GetAllServicesAsync()
    {
        try
        {
           return await _dockerClient.Swarm.ListServicesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Error retrieving services from Docker Swarm", ex);
        }
    }

    public async Task<IEnumerable<ContainerListResponse>> GetAllContainersAsync()
    {
        try
        {
            return await _dockerClient.Containers.ListContainersAsync(
                new ContainersListParameters { All = true }
            );
        }
        catch (Exception ex)
        {
            throw new Exception("Error retrieving containers from Docker Swarm", ex);
        }
    }

    public async Task<IEnumerable<NodeListResponse>> GetAllNodesAsync()
    {
        try
        {
            return await _dockerClient.Swarm.ListNodesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Error retrieving nodes from Docker Swarm", ex);
        }
    }

    public async Task<SwarmService> GetServiceByIdAsync(string serviceId)
    {
        try
        {
            return await _dockerClient.Swarm.InspectServiceAsync(serviceId);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving service {serviceId} from Docker Swarm", ex);
        }
    }
}
