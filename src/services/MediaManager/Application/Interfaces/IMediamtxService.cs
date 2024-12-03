namespace Application.Interfaces;

public interface IMediamtxService
{
    Task<bool> AddPathAsync(string pathName, string source, string publishUser, string publishPass);
    Task<bool> RemovePathAsync(string pathName);
    Task<Dictionary<string, PathConfig>> GetPathsAsync();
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