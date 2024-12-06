namespace Application.DTOs;

public class Task
{
    public string Id { get; set; } = string.Empty;
    public string ServiceId { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string NodeId { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string DesiredState { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = new();
    public ContainerStatus ContainerStatus { get; set; } = new();
}

public class TaskStatus
{
    public DateTime? Timestamp { get; set; }
    public string State { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Err { get; set; } = string.Empty;
}

public class ContainerStatus
{
    public string ContainerId { get; set; } = string.Empty;
    public int? ExitCode { get; set; }
    public string Pid { get; set; } = string.Empty;
}
