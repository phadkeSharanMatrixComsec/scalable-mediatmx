using Docker.DotNet.Models;
using Application.DTOs;

namespace Application.Interfaces;

/// <summary>
/// Interface for retrieving Docker Swarm information
/// </summary>
public interface IDockerSwarmService
{

    Task<string?> GetMediamMtxServiceId();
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
    /// <returns>List of Node</returns>
    Task<List<Node>> GetAllActiveNodesAsync();

    /// <summary>
    /// Gets detailed information about a specific service
    /// </summary>
    /// <param name="serviceId">The ID of the service</param>
    /// <returns>Detailed SwarmServiceInfo</returns>
    Task<SwarmService> GetServiceByIdAsync(string serviceId);

    // /// <summary>
    // /// Gets the mediamtx service
    // /// </summary>
    // Task GetMediamtxServiceAsync();

    /// <summary>
    /// Gets all tasks in the Docker Swarm
    /// </summary>
    /// <returns>List of Task DTOs</returns>
    Task<IEnumerable<DTOs.Task>> GetAllTasksAsync();

    /// <summary>
    /// Gets tasks for a specific service
    /// </summary>
    /// <param name="serviceId">ID of the service</param>
    /// <returns>List of Task DTOs for the specified service</returns>
    Task<List<DTOs.Task>> GetTasksByServiceAsync(string serviceId);

    /// <summary>
    /// Gets tasks running on a specific node
    /// </summary>
    /// <param name="nodeId">ID of the node</param>
    /// <returns>List of Task DTOs running on the specified node</returns>
    Task<IEnumerable<DTOs.Task>> GetTasksByNodeAsync(string nodeId);
}
