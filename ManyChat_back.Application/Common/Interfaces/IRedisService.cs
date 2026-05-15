namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IRedisService<T>
    {
        Task<T> GetAsync(string key);
        Task<bool> SetAsync(string key, T value, TimeSpan expiration);
        Task<bool> RemoveAsync(string key);
        Task<bool> ExistsAsync(string key);
        Task<bool> ClearAsync();
    }
}
