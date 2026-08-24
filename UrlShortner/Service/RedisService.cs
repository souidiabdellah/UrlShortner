using StackExchange.Redis;
using UrlShortner.IService;

namespace UrlShortner.Service
{
    public class RedisService : IRedisService
    {
        private readonly IDatabase _database;

        public RedisService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<string?> GetAsync(string key)
        {
            var value = await _database.StringGetAsync(key);

            return value.HasValue
                ? value.ToString()
                : null;
        }

        public async Task SetAsync(
            string key,
            string value,
            TimeSpan? expiration = null)
        {
            await _database.StringSetAsync(
                key,
                value,
                (Expiration)expiration);
        }

        public async Task DeleteAsync(string key)
        {
            await _database.KeyDeleteAsync(key);
        }

        public async Task<long> IncrementAsync(string key)
        {
            return await _database.StringIncrementAsync(key);
        }
    }
}
