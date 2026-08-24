using UrlShortner.DTO;
using UrlShortner.Models;

namespace UrlShortner.IRepositories
{
    public interface IShortUrlRepository
    {
        Task<ShortUrl> CreateAsync(ShortUrl Url);
        Task<ShortUrl?> GetByShortCodeAsync(string shortCode);
        Task<ShortUrl> GetStatsByShortCodeAsync(string shortCode);
        Task<ShortUrl?> GetByIdAsync(int id);
        Task<bool> DeleteByShortCodeAsync(string shortCode);
        Task<ShortUrl> UpdateAsync(ShortUrl url);
        Task IncrementClickCountAsync(string shortCode);

    }
}
