using System.Text.Json;
using ManyChat_back.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace ManyChat_back.InfraStructre.Services.RedisServices
{
    public class RedisService<T> : IRedisService<T>
    {
        private readonly IDistributedCache _distributedCache;

        private readonly ILogger<RedisService<T>> _logger;

        private readonly IConnectionMultiplexer _redisConnection;

        public RedisService(
            IDistributedCache distributedCache,
            ILogger<RedisService<T>> logger,
            IConnectionMultiplexer redisConnection
        )
        {
            _distributedCache = distributedCache;
            _logger = logger;
            _redisConnection = redisConnection;
        }

        public async Task<bool> ClearAsync()
        {
            try
            {
                var server = _redisConnection.GetServer(_redisConnection.GetEndPoints().First());
                await server.FlushDatabaseAsync();
                _logger.LogInformation("Redis cache cleared successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing Redis");
                return false;
            }
        }

        public async Task<bool> ExistsAsync(string key)
        {
            return await _distributedCache.GetStringAsync(key) != null;
        }

        public async Task<T> GetAsync(string key)
        {
            try
            {
                var value = await _distributedCache.GetStringAsync(key);
                if (value == null)
                {
                    _logger.LogInformation("Value not found in Redis");
                    return default;
                }
                _logger.LogInformation("Value retrieved from Redis successfully");
                return JsonSerializer.Deserialize<T>(value) ?? default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving value from Redis");
                return default;
            }
        }

        public async Task<bool> RemoveAsync(string key)
        {
            try
            {
                await _distributedCache.RemoveAsync(key);
                _logger.LogInformation("Value removed from Redis successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing value from Redis");
                return false;
            }
        }

        public async Task<bool> SetAsync(string key, T value, TimeSpan expiration)
        {
            try
            {
                await _distributedCache.SetStringAsync(
                    key,
                    JsonSerializer.Serialize(value),
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.UtcNow.Add(expiration),
                    }
                );
                _logger.LogInformation("Value set in Redis successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting value in Redis");
                return false;
            }
        }
    }
}
