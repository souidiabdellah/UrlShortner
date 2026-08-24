using UrlShortner.Data;
using UrlShortner.IRepositories;
using UrlShortner.Models;
using Microsoft.EntityFrameworkCore;
using UrlShortner.DTO;

namespace UrlShortner.Repositories
{
    public class ShortUrlRepository : IShortUrlRepository
    {
        private readonly AppDbContext _context;
        public ShortUrlRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ShortUrl> CreateAsync(ShortUrl Url)
        {
            await _context.ShortUrl.AddAsync(Url);
            await _context.SaveChangesAsync();
            return Url;
        }

        public async Task<bool> DeleteByShortCodeAsync(string shortCode)
        {
            var url = await _context.ShortUrl
            .FirstOrDefaultAsync(x => x.ShortCode == shortCode);

            if(url == null)
                return false;

            _context.Remove(url);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ShortUrl?> GetByIdAsync(int id)
        {
            return await _context.ShortUrl
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ShortUrl?> GetByShortCodeAsync(string shortCode)
        {
            return await _context.ShortUrl
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode);
        }

        public async Task<ShortUrl> GetStatsByShortCodeAsync(string shortCode)
        {
            var shortUrl = await _context.ShortUrl
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode);

            return shortUrl ?? throw new InvalidOperationException("Short URL not found.");
        }

        public async Task<ShortUrl> UpdateAsync(ShortUrl url)
        {
            _context.ShortUrl.Update(url);

            await _context.SaveChangesAsync();

            return url;
        }
        public async Task IncrementClickCountAsync(string shortCode)
        {
            Console.WriteLine($"🔵 Incrementing clicks for: {shortCode}");

            var affectedRows = await _context.ShortUrl
                .Where(x => x.ShortCode == shortCode)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        x => x.ClickCount,
                        x => x.ClickCount + 1));

            Console.WriteLine(
                $"🟢 SQL increment completed. Rows affected: {affectedRows}");
        }
    }
}
