using UrlShortner.DTO;
using UrlShortner.Models;

namespace UrlShortner.IService
{
    public interface IShortUrlService
    {
        Task<ResponceShortUrlDto> CreateShortUrlAsync(CreateShortUrlDto originalUrl);
        Task<string?> GetByShortCodeAsync(string shortCode);
        Task<ShortUrl> GetStatsByShortCodeAsync(string shortCode);
    }
}
