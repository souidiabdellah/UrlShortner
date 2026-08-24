using Microsoft.AspNetCore.Mvc;
using UrlShortner.DTO;
using UrlShortner.IService;
using UrlShortner.Service;

namespace UrlShortner.Controllers
{
    public class ShortUrlController : BaseController
    {
        private readonly IShortUrlService _urlService;
        private readonly IRedisService _redisService;

        public ShortUrlController(IShortUrlService urlService, IRedisService redisService)
        {
            _urlService = urlService;
            _redisService = redisService;
        }

        [HttpPost("urls")]
        public async Task<IActionResult> CreateShortUrl(CreateShortUrlDto dto)
        {
            var result = await _urlService.CreateShortUrlAsync(dto);

            return Ok(result);
        }

        [HttpGet("~/{shortCode}")]
        public async Task<IActionResult> RedirectToOriginalUrl(string shortCode)
        {
            try
            {
                var originalUrl = await _urlService
                    .GetByShortCodeAsync(shortCode);

                return Redirect(originalUrl!);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(410, new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("~/{shortCode}/stats")]
        public async Task<IActionResult> GetShortUrlStats(string shortCode)
        {
            var originalUrl = await _urlService
                              .GetStatsByShortCodeAsync(shortCode);
            if (originalUrl == null)
                return NotFound("Short URL not found.");

            // Assuming you have a method to get the stats, you can implement it in your service
            
            return Ok(originalUrl);
        }

        [HttpGet("redis-test")]
        public async Task<IActionResult> RedisTest()
        {
            await _redisService.SetAsync(
                "test",
                "Hello Redis!",
                TimeSpan.FromMinutes(5));

            var value = await _redisService.GetAsync("test");

            return Ok(value);
        }
    }
}
