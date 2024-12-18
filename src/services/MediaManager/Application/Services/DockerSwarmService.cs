using Application.DTOs;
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

    public async Task<List<Node>> GetAllActiveNodesAsync()
    {
        try
        {
            var nodes = await _dockerClient.Swarm.ListNodesAsync();

            return nodes.Select(MapToNode).Where(n => n.Status == "ready").ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Error retrieving nodes from Docker Swarm", ex);
        }
    }

    public async Task<IEnumerable<NodeListResponse>> GetAllNodesAsyncOriginal()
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

    private Node MapToNode(NodeListResponse node)
    {
        return new Node
        {
            Id = node.ID,
            Hostname = node.Description?.Hostname ?? string.Empty,
            Role = node.Spec?.Role ?? string.Empty,
            Status = node.Status?.State ?? string.Empty,
            Availability = node.Spec?.Availability ?? string.Empty,
            ManagerStatus = node.ManagerStatus?.Leader == true ? "Leader" : 
                          node.ManagerStatus?.Reachability ?? "Worker",
            Address = node.Status?.Addr ?? string.Empty,
            Resources = new NodeResources
            {
                NanoCPUs = node.Description?.Resources?.NanoCPUs ?? 0,
                MemoryBytes = node.Description?.Resources?.MemoryBytes ?? 0
            }
        };
    }

    public async Task<IEnumerable<DTOs.Task>> GetAllTasksAsync()
    {
        try
        {
            var tasks = await _dockerClient.Tasks.ListAsync();
            var services = await GetAllServicesAsync();
            var serviceNameMap = services.ToDictionary(s => s.ID, s => s.Spec.Name);
            
            return tasks.Select(t => MapToTask(t, serviceNameMap)).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Error retrieving tasks from Docker Swarm", ex);
        }
    }

    public async Task<string?> GetMediamMtxServiceId()
    {
        var services = await _dockerClient.Swarm.ListServicesAsync();
        var mediamtx = services.FirstOrDefault(s => s.Spec.Name == "media_mediamtx");
        return mediamtx?.ID;
    }

    public async Task<List<DTOs.Task>> GetTasksByServiceAsync(string serviceId)
    {
        try
        {
            var tasks = await _dockerClient.Tasks.ListAsync(new TasksListParameters
            {
                Filters = new Dictionary<string, IDictionary<string, bool>>
                {
                    ["service"] = new Dictionary<string, bool> { [serviceId] = true }
                }
            });

            var service = await GetServiceByIdAsync(serviceId);
            var serviceNameMap = new Dictionary<string, string> { [serviceId] = service.Spec.Name };

            var mapped = tasks.Select(t => MapToTask(t, serviceNameMap)).ToList();
            // return  tasks.Select(t => MapToTask(t, serviceNameMap)).ToList();
            
            return mapped.Where(t => t.Status.State == "Running").ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving tasks for service {serviceId}", ex);
        }
    }

    public async Task<IEnumerable<DTOs.Task>> GetTasksByNodeAsync(string nodeId)
    {
        try
        {
            var tasks = await _dockerClient.Tasks.ListAsync(new TasksListParameters
            {
                Filters = new Dictionary<string, IDictionary<string, bool>>
                {
                    ["node"] = new Dictionary<string, bool> { [nodeId] = true }
                }
            });

            var services = await GetAllServicesAsync();
            var serviceNameMap = services.ToDictionary(s => s.ID, s => s.Spec.Name);

            return tasks.Select(t => MapToTask(t, serviceNameMap)).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving tasks for node {nodeId}", ex);
        }
    }

    private static DTOs.Task MapToTask(TaskResponse task, IDictionary<string, string> serviceNameMap)
    {
        return new DTOs.Task
        {
            Id = task.ID,
            ServiceId = task.ServiceID,
            ServiceName = serviceNameMap.TryGetValue(task.ServiceID, out var name) ? name : string.Empty,
            NodeId = task.NodeID,
            State = task.Status?.State.ToString() ?? string.Empty,
            DesiredState = task.DesiredState.ToString(),
            Error = task.Status?.Err ?? string.Empty,
            Status = new DTOs.TaskStatus
            {
                Timestamp = task.Status?.Timestamp,
                State = task.Status?.State.ToString() ?? string.Empty,
                Message = task.Status?.Message ?? string.Empty,
                Err = task.Status?.Err ?? string.Empty
            },
            ContainerStatus = new DTOs.ContainerStatus
            {
                ContainerId = task.Status?.ContainerStatus?.ContainerID ?? string.Empty,
                Pid = task.Status?.ContainerStatus?.PID.ToString() ?? string.Empty
            }
        };
    }
}
