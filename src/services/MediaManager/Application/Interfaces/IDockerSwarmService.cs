using Docker.DotNet.Models;

namespace Application.Interfaces;

/// <summary>
/// Interface for retrieving Docker Swarm information
/// </summary>
public interface IDockerSwarmService
{
    /// <summary>
    /// Retrieves all services in the Docker Swarm
    /// </summary>
    /// <returns>List of SwarmServiceInfo</returns>
    Task<IEnumerable<SwarmService>> GetAllServicesAsync();

    /// <summary>
    /// Retrieves all containers in the Docker Swarm
    /// </summary>
    /// <returns>List of SwarmContainerInfo</returns>
    Task<IEnumerable<ContainerListResponse>> GetAllContainersAsync();

    /// <summary>
    /// Retrieves all nodes in the Docker Swarm
    /// </summary>
    /// <returns>List of SwarmNodeInfo</returns>
    Task<IEnumerable<NodeListResponse>> GetAllNodesAsync();

    /// <summary>
    /// Gets detailed information about a specific service
    /// </summary>
    /// <param name="serviceId">The ID of the service</param>
    /// <returns>Detailed SwarmServiceInfo</returns>
    Task<SwarmService> GetServiceByIdAsync(string serviceId);
}
