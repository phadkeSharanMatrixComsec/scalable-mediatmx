// using System.Runtime.InteropServices;
// using System.Security.Cryptography;
// using System.Text;
// using System.Text.Json;
// using Application.Interfaces;

// namespace Application.Services;

// public class StreamManager : IStreamManager
// {

//     private IMediamtxService _mediamtxService;
//     private IDockerSwarmService _dockerSwarmService;

//     private IPrometheusService _prometheusService;

//     public StreamManager(IMediamtxService mediamtxService, IDockerSwarmService dockerSwarmService, IPrometheusService prometheusService)
//     {
//         _mediamtxService = mediamtxService;
//         _dockerSwarmService = dockerSwarmService;
//         _prometheusService = prometheusService;
//     }


//     public async Task<string> AssignRtspToMediamtx(string rtspURL)
//     {
//         var mediamtxSwarmServiceId = await GetMediamMtxServiceId() ?? throw new Exception($"Cannot find Mediamtx Service");

//         var mediamtxTasks = await _dockerSwarmService.GetTasksByServiceAsync(mediamtxSwarmServiceId);

//         var optimalMediaMtxInstance = await GetOptimalInstance(mediamtxTasks);

//         Console.WriteLine("isntance id ");
//         Console.WriteLine(optimalMediaMtxInstance.Id);

//         var mediamtxBaseUrl = await GetMediamtxBaseUrl(optimalMediaMtxInstance);

//         Console.WriteLine("mediamtx base");
//         Console.WriteLine(mediamtxBaseUrl);


//         var newPath = GetRtspHash(rtspURL, 10);

//         var publishResult = await _mediamtxService.AddPathAsync(newPath, rtspURL, mediamtxBaseUrl);

//         if (publishResult)
//         {
//             return await GetLiveViewUrl(optimalMediaMtxInstance, newPath);
//         }

//         else
//         {
//             return string.Empty;
//         }
//     }

//     public async Task<string> GetMediamtxBaseUrl(DTOs.Task mediamtxInstance)
//     {
//         var allNodes = await _dockerSwarmService.GetAllActiveNodesAsync();
//         var targetNode = allNodes.FirstOrDefault(n => n.Id == mediamtxInstance.NodeId);

//         var ip = targetNode?.Address ?? string.Empty;

//         return $"http://{ip}:9997";
//     }

//     public async Task<string> GetLiveViewUrl(DTOs.Task mediamtxInstance, string path)
//     {
//         var allNodes = await _dockerSwarmService.GetAllActiveNodesAsync();
//         var targetNode = allNodes.FirstOrDefault(n => n.Id == mediamtxInstance.NodeId);

//         var ip = targetNode?.Address ?? string.Empty;

//         return $"http://{ip}:8888/{path}";
//     }

//     public async Task<string?> GetMediamMtxServiceId()
//     {
//         var services = await _dockerSwarmService.GetAllServicesAsync();
//         var mediamtx = services.FirstOrDefault(s => s.Spec.Name == "media_mediamtx");
//         return mediamtx?.ID;
//     }


//     // public async Task<DTOs.Task> GetOptimalInstance(IEnumerable<DTOs.Task> mediamtxTasks)
//     // {
//     //     Console.WriteLine("inside optimal");
//     //     Console.WriteLine(mediamtxTasks.ToList().Count);
//     //     Dictionary<double, DTOs.Task> metricsInstancePairs = [];
//     //     double lowest = double.MaxValue;

//     //     foreach (var mediamtxTask in mediamtxTasks)
//     //     {

//     //         Console.WriteLine("Instance Task");
//     //         Console.WriteLine(mediamtxTask.ServiceName);
//     //         Console.WriteLine(mediamtxTask.Id);

//     //         var query = _prometheusService.BuildContainerMemoryQuery(mediamtxTask.ServiceName, mediamtxTask.NodeId, mediamtxTask.Id);
//     //         var queryResult = await _prometheusService.QueryAsync(query);

//     //         Console.WriteLine("query rteulst ");
//     //         Console.WriteLine(queryResult);

//     //         var result  = GetPromQueryResultValue(queryResult);

//     //         if(result < lowest)
//     //         {
//     //             lowest = result;
//     //         }

//     //         Console.WriteLine("result ");
//     //         Console.WriteLine(result);

//     //         metricsInstancePairs.Add(result, mediamtxTask);
//     //     }

//     //     Console.WriteLine("result ");
//     //     Console.WriteLine(metricsInstancePairs[lowest]);

//     //     return metricsInstancePairs[lowest];
//     // }


//     // public double GetPromQueryResultValue(string promQueryResult)
//     // {
//     //     Console.WriteLine("start parse");
//     //     Console.WriteLine(promQueryResult);
//     //     // Parse JSON
//     //     var doc = JsonDocument.Parse(promQueryResult);
        
//     //     // Extract "value"
//     //     var value = doc
//     //         .RootElement
//     //         .GetProperty("data")
//     //         .GetProperty("result")[1];

//     //     Console.WriteLine("response parts");
//     //     Console.WriteLine(value);

//     //     return double.Parse(value.ToString());
//     // }

//     public static string GetRtspHash(string input, int length)
//     {
//         // Step 1: Hash the input using SHA256
//         using var sha256 = SHA256.Create();
//         byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

//         // Step 2: Convert hash bytes to a Base64 or Hex string
//         string base64Hash = Convert.ToBase64String(hashBytes);

//         // Step 3: Remove non-alphanumeric characters and truncate to desired length
//         string alphanumericHash = new string(base64Hash.Where(char.IsLetterOrDigit).ToArray());

//         // Ensure the string is at least as long as the required length
//         if (alphanumericHash.Length < length)
//         {
//             throw new ArgumentException($"Cannot generate a string of length {length} from the input.");
//         }

//         return alphanumericHash.Substring(0, length);
//     }

// }
