namespace UrlShortner.Events
{
    public class UrlClickedEvent
    {
        public string ShortCode { get; set; } = string.Empty;
        public DateTime ClickedAt { get; set; }
    }
}
