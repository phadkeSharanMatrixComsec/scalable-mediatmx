using System;
using System.Net.Http;
using System.Text.Json;
using Application.Interfaces;

namespace Application.Services;

public class PrometheusService : IPrometheusService
{
    private readonly HttpClient _httpClient;

    public PrometheusService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://prometheus:9090/");
    }

    public async Task<string> QueryAsync(string query)
    {
        try
        {
            Console.WriteLine("query async");

            var url = $"api/v1/query?query={Uri.EscapeDataString(query)}";

            Console.WriteLine(_httpClient.BaseAddress);
            Console.WriteLine(url);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            Console.WriteLine("res");
            Console.WriteLine(response);

            var content = await response.Content.ReadAsStringAsync();
            return content; // Raw JSON response        
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

    }

    public async Task<string> QueryRangeAsync(string query, DateTime start, DateTime end, TimeSpan step)
    {
        var url = $"/api/v1/query_range?query={Uri.EscapeDataString(query)}&start={start:o}&end={end:o}&step={step.TotalSeconds}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return content; // Raw JSON response
    }

    public string BuildContainerCPUQuery(string serviceName, string nodeId, string taskId)
    {
        string name = $"{serviceName}.{nodeId}.{taskId}";
        return $"sum(rate(container_cpu_usage_seconds_total{{name=\"{name}\"}}[5m])) / sum(machine_cpu_cores) * 100";
    }

    public string BuildContainerMemoryQuery(string serviceName, string nodeId, string taskId)
    {
        string name = $"{serviceName}.{nodeId}.{taskId}";
        // return $"sum(rate(container_memory_usage_bytes{{name=\"{name}\"}}[5m])) / sum(node_memory_MemTotal_bytes) * 100";

        return $"scalar(avg_over_time(container_memory_usage_bytes{{name=\"{name}\"}}[5m]))";
    }

    public async Task<DTOs.Task> GetOptimalInstance(List<DTOs.Task> mediamtxTasks)
    {
        Console.WriteLine("inside optimal");
        Console.WriteLine(mediamtxTasks.ToList().Count);
        Dictionary<double, DTOs.Task> metricsInstancePairs = [];
        double lowest = double.MaxValue;

        foreach (var mediamtxTask in mediamtxTasks)
        {

            Console.WriteLine("Instance Task");
            Console.WriteLine(mediamtxTask.ServiceName);
            Console.WriteLine(mediamtxTask.Id);

            var query = BuildContainerMemoryQuery(mediamtxTask.ServiceName, mediamtxTask.NodeId, mediamtxTask.Id);
            Console.WriteLine(query);
            var queryResult = await QueryAsync(query);

            Console.WriteLine("query rteulst ");
            Console.WriteLine(queryResult);

            var result = GetPromQueryResultValue(queryResult);

            if (result < lowest)
            {
                lowest = result;
            }

            Console.WriteLine("result ");
            Console.WriteLine(result);

            metricsInstancePairs.Add(result, mediamtxTask);
        }

        Console.WriteLine("result ");
        Console.WriteLine(metricsInstancePairs[lowest]);

        return metricsInstancePairs[lowest];
    }

    public static double GetPromQueryResultValue(string promQueryResult)
    {
        Console.WriteLine("start parse");
        Console.WriteLine(promQueryResult);
        // Parse JSON
        var doc = JsonDocument.Parse(promQueryResult);

        // Extract "value"
        var value = doc
            .RootElement
            .GetProperty("data")
            .GetProperty("result")[1];

        Console.WriteLine("response parts");
        Console.WriteLine(value);

        return double.Parse(value.ToString());
    }

}
