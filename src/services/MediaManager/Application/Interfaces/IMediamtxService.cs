namespace Application.Interfaces;

public interface IMediamtxService
{
    Task<bool> AddPathAsync(string pathName, string source, string mediamtxbaseUrl);
    Task<bool> RemovePathAsync(string pathName, string mediamtxbaseUrl);
    Task<Dictionary<string, PathConfig>> GetPathsAsync(string mediamtxbaseUrl);
}


public class PathConfig
{
    public string Source { get; set; }
    public string Name { get; set; }
    public string? SourceProtocol { get; set; }
    public string? PublishUser { get; set; }
    public string? PublishPass { get; set; }
    public bool? RunOnInit { get; set; }
    public bool? RunOnDemand { get; set; }
}