using System;
using System.Net.Http;
using Application.Interfaces;

namespace Application.Services;

public class PrometheusService : IPrometheusService
{
    private readonly HttpClient _httpClient;

    public PrometheusService(HttpClient httpClient) 
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://prometheus:9090");
    }

    public async Task<string> QueryAsync(string query)  
    {
        var url = $"/api/v1/query?query={Uri.EscapeDataString(query)}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return content; // Raw JSON response
    }

    public async Task<string> QueryRangeAsync(string query, DateTime start, DateTime end, TimeSpan step)
    {
        var url = $"/api/v1/query_range?query={Uri.EscapeDataString(query)}&start={start:o}&end={end:o}&step={step.TotalSeconds}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return content; // Raw JSON response
    }
}
