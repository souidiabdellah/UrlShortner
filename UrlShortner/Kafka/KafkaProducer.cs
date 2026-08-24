using Confluent.Kafka;
using System.Text.Json;
using UrlShortner.Events;

namespace UrlShortner.Kafka
{
    public class KafkaProducer : IKafkaProducer, IDisposable
    {
        private readonly IProducer<string, string> _producer;

        public KafkaProducer(IConfiguration configuration)
        {
            var config = new ProducerConfig
            {
                BootstrapServers =
                    configuration["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<string, string>(config)
                .Build();
        }

        public async Task PublishUrlClickedAsync(
            UrlClickedEvent clickEvent)
        {
            var message = JsonSerializer.Serialize(clickEvent);

            await _producer.ProduceAsync(
                "url-clicked-parallel",
                new Message<string, string>
                {
                    Key = clickEvent.ShortCode,
                    Value = message
                });
        }

        public void Dispose()
        {
            _producer.Flush(TimeSpan.FromSeconds(5));
            _producer.Dispose();
        }
    }
}
