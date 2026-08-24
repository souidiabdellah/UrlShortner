using Confluent.Kafka;
using System.Text.Json;
using UrlShortner.Events;
using UrlShortner.IRepositories;

namespace UrlShortner.Kafka
{
    public class KafkaConsumer : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;

        public KafkaConsumer(
            IConfiguration configuration,
            IServiceScopeFactory scopeFactory)
        {
            _configuration = configuration;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers =
                    _configuration["Kafka:BootstrapServers"],

                GroupId = "url-shortener-consumer",

                AutoOffsetReset = AutoOffsetReset.Earliest,

                EnableAutoCommit = true
            };

            using var consumer =
                new ConsumerBuilder<string, string>(config)
                    .Build();

            consumer.Subscribe("url-clicked-parallel");

            Console.WriteLine(
                "🚀 Kafka Consumer started");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var result =
                            consumer.Consume(stoppingToken);

                        Console.WriteLine(
                            $"📩 Event received: {result.Message.Value}");

                        var clickEvent =
                            JsonSerializer.Deserialize<UrlClickedEvent>(
                                result.Message.Value);

                        if (clickEvent == null)
                            continue;

                        using var scope =
                            _scopeFactory.CreateScope();

                        var repository =
                            scope.ServiceProvider
                                .GetRequiredService<IShortUrlRepository>();

                        await repository.IncrementClickCountAsync(
                            clickEvent.ShortCode);

                        Console.WriteLine(
                            $"✅ ClickCount incremented for {clickEvent.ShortCode}");
                    }
                    catch (ConsumeException ex)
                    {
                        Console.WriteLine(
                            $"❌ Kafka error: {ex.Error.Reason}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                consumer.Close();
            }
        }
    }
}
