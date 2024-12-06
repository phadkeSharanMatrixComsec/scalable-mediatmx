namespace Application.DTOs;

public class Node
{
    public string Id { get; set; } = string.Empty;
    public string Hostname { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
    public string ManagerStatus { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Dictionary<string, string>? Labels { get; set; } = new();
    public NodeResources Resources { get; set; } = new();
}

public class NodeResources
{
    public long NanoCPUs { get; set; }
    public long MemoryBytes { get; set; }
}
