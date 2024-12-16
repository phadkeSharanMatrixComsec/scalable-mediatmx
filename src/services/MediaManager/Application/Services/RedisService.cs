using System.Text.Json;
using Application.Interfaces;
using StackExchange.Redis;

namespace Application.Services;

public class RedisService : IRedisService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly IDatabase _db;

    public RedisService(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _db = redis.GetDatabase();
    }

    public static string PrependNamespace(string key, string nameSpace) => $"{nameSpace}:{key}";

    public static string GetPathFromNamespace(string value)
    {
        return value.Split(":")[1];
    }

    // Asynchronous Methods
    public async Task<string> StringGetAsync(string key)
    {
        try
        {
            var value = await _db.StringGetAsync(key);
            if (value.IsNull)
                return string.Empty;

            Console.WriteLine(value);
            // return value.ToString();
            return JsonSerializer.Deserialize<string>(value!) ?? "";

        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        var serializedValue = JsonSerializer.Serialize(value);
        await _db.StringSetAsync(key, serializedValue, expiry);
    }

    public async Task<bool> DeleteAsync(string key)
    {
        return await _db.KeyDeleteAsync(key);
    }

    public async Task<bool> KeyExistsAsync(string key)
    {
        return await _db.KeyExistsAsync(key);
    }

    // Synchronous Methods
    public T? Get<T>(string key)
    {
        var value = _db.StringGet(key);
        if (value.IsNull)
            return default;

        return JsonSerializer.Deserialize<T>(value!);
    }

    public void Set<T>(string key, T value, TimeSpan? expiry = null)
    {
        var serializedValue = JsonSerializer.Serialize(value);
        _db.StringSet(key, serializedValue, expiry);
    }

    public bool Delete(string key)
    {
        return _db.KeyDelete(key);
    }

    public bool KeyExists(string key)
    {
        return _db.KeyExists(key);
    }

    public async Task<List<string>> GetAllKeysFromNamespaceAsync(string nameSpace)
    {
        var keys = new List<string>();
        var server = _redis.GetServer(_redis.GetEndPoints().First()); // Get the first endpoint
        await foreach (var key in server.KeysAsync(pattern: nameSpace + "*"))
        {
            keys.Add(key.ToString());
        }
        return keys;
    }

    public List<string> GetAllKeysFromNamespace(string nameSpace)
    {
        var keys = new List<string>();
        var server = _redis.GetServer(_redis.GetEndPoints().First()); // Get the first endpoint
        foreach (var key in server.Keys(pattern: nameSpace + "*"))
        {
            keys.Add(key.ToString());
        }
        return keys;
    }

}

