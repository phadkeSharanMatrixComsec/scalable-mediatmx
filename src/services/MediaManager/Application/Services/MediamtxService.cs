using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Application.Interfaces;

namespace Application.Services
{


    public class MediamtxService : IMediamtxService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public MediamtxService(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient = httpClient;
            _apiBaseUrl = configuration["Mediamtx:ApiUrl"] ?? "http://mediamtx:9997";
        }

        public async Task<bool> AddPathAsync(string pathName, string source, string publishUser, string publishPass)
        {
            var pathConfig = new PathConfig
            {
                Name = pathName,
                Source = source
            };

            var content = new StringContent(
                JsonSerializer.Serialize(pathConfig),
                Encoding.UTF8,  
                "application/json");

            var response = await _httpClient.PostAsync(
                $"{_apiBaseUrl}/v3/config/paths/add/{pathName}",
                content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemovePathAsync(string pathName)
        {
            var response = await _httpClient.DeleteAsync(
                $"{_apiBaseUrl}/v3/config/paths/delete/{pathName}");

            return response.IsSuccessStatusCode;
        }

        public async Task<Dictionary<string, PathConfig>> GetPathsAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/v3/config/paths");
            
            if (!response.IsSuccessStatusCode)
                return new Dictionary<string, PathConfig>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Dictionary<string, PathConfig>>(content) 
                   ?? new Dictionary<string, PathConfig>();
        }
    }


}
