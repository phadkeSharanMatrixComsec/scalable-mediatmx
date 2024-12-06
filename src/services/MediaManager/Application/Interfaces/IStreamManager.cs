namespace Application.Interfaces;

public interface IStreamManager
{
    /// <summary>
    /// Assigns an RTSP stream to an optimal MediaMTX instance.
    /// </summary>
    /// <param name="rtspURL">The RTSP URL of the stream.</param>
    /// <returns>Base URL of the assigned MediaMTX instance.</returns>
    Task<string> AssignRtspToMediamtx(string rtspURL);

    /// <summary>
    /// Gets the base URL of the specified MediaMTX instance.
    /// </summary>
    /// <param name="mediamtxInstance">The MediaMTX task instance.</param>
    /// <returns>Base URL of the MediaMTX instance.</returns>
    Task<string> GetMediamtxBaseUrl(DTOs.Task mediamtxInstance);

    /// <summary>
    /// Retrieves the service ID of the MediaMTX service.
    /// </summary>
    /// <returns>The service ID of the MediaMTX service, or null if not found.</returns>
    Task<string?> GetMediamMtxServiceId();

    /// <summary>
    /// Identifies the optimal MediaMTX instance based on resource usage.
    /// </summary>
    /// <param name="mediamtxTasks">List of MediaMTX tasks.</param>
    /// <returns>The optimal MediaMTX task instance.</returns>
    Task<DTOs.Task> GetOptimalInstance(IEnumerable<DTOs.Task> mediamtxTasks);

    /// <summary>
    /// Extracts the value from a Prometheus query result.
    /// </summary>
    /// <param name="promQueryResult">The Prometheus query result as a JSON string.</param>
    /// <returns>The extracted value as a double.</returns>
    double GetPromQueryResultValue(string promQueryResult);
}
