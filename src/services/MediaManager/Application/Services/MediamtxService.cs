using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Application.Interfaces;
using Application.DTOs;

namespace Application.Services;
public class MediamtxService : IMediamtxService
{
    private readonly HttpClient _httpClient;

    public MediamtxService(IConfiguration configuration, HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> AddPathAsync(string pathName, string source, string mediamtxbaseUrl)
    {
        var pathConfig = new
        {
            name = pathName,
            source
        };

        var content = new StringContent(
            JsonSerializer.Serialize(pathConfig),
            Encoding.UTF8,
            "application/json");

        // var jsonContent = new StringContent(JsonSerializer.Serialize(content), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            $"{mediamtxbaseUrl}/v3/config/paths/add/{pathName}",
            content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RemovePathAsync(string pathName, string mediamtxbaseUrl)
    {
        var response = await _httpClient.DeleteAsync(
            $"{mediamtxbaseUrl}/v3/config/paths/delete/{pathName}");

        return response.IsSuccessStatusCode;
    }

    public async Task<Dictionary<string, PathConfig>> GetPathsAsync(string mediamtxbaseUrl)
    {
        var response = await _httpClient.GetAsync($"{mediamtxbaseUrl}/v3/config/paths");

        if (!response.IsSuccessStatusCode)
            return new Dictionary<string, PathConfig>();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Dictionary<string, PathConfig>>(content)
               ?? new Dictionary<string, PathConfig>();
    }

    public static string GetMediamtxApiBaseUrl(List<Node> nodes, string nodeId)
    {
        var targetNode = nodes.FirstOrDefault(n => n.Id == nodeId);

        var ip = targetNode?.Address ?? throw new Exception("node IP Address Empty");

        return $"http://{ip}:9997";
    }

}
