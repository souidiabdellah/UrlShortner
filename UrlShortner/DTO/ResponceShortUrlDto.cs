namespace UrlShortner.DTO
{
    public class ResponceShortUrlDto
    {
        public int Id { get; set; }

        public string OriginalUrl { get; set; } = string.Empty;

        public string ShortCode { get; set; } = string.Empty;
        public DateTime? ExpiresAt { get; set; }

        public string ShortUrl { get; set; } = string.Empty;
    }
}
