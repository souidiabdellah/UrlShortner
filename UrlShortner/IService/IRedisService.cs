namespace UrlShortner.IService
{
    public interface IRedisService
    {
        Task<string?> GetAsync(string key);

        Task SetAsync(
            string key,
            string value,
            TimeSpan? expiration = null);

        Task DeleteAsync(string key);
        Task<long> IncrementAsync(string key);
    }
}
