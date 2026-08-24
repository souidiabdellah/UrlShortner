using UrlShortner.Events;

namespace UrlShortner.Kafka
{
    public interface IKafkaProducer
    {
        Task PublishUrlClickedAsync(UrlClickedEvent clickEvent);
    }
}
