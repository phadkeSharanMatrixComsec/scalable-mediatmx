using System;

namespace Application.Interfaces;

public interface IPrometheusService
{
    public Task<string> QueryAsync(string query);
    public Task<string> QueryRangeAsync(string query, DateTime start, DateTime end, TimeSpan step);
    public string BuildContainerCPUQuery(string serviceName, string nodeId, string taskId);
    public string BuildContainerMemoryQuery(string serviceName, string nodeId, string taskId);
    public Task<DTOs.Task> GetOptimalInstance(List<DTOs.Task> mediamtxTasks);

}
