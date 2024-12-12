namespace Application.Interfaces;

public interface IRedisService
{
    Task<string> StringGetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
    Task<bool> DeleteAsync(string key);
    Task<bool> KeyExistsAsync(string key);

    public T? Get<T>(string key);
    public void Set<T>(string key, T value, TimeSpan? expiry = null);
    public bool Delete(string key);
    public bool KeyExists(string key);
    public Task<List<string>> GetAllKeysFromNamespaceAsync(string nameSpace);
    public List<string> GetAllKeysFromNamespace(string nameSpace);
}
