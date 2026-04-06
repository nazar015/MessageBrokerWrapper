using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMqSetup.Common;
using RabbitMqSetup.Interfaces;
using System.Text;
using System.Text.Json;

namespace RabbitMqSetup.Implementations
{
    public class RabbitMqWrapper : IRabbitMqWrapper
    {
        private readonly RetryPolicy _retryPolicy;
        private readonly IChannel _channel;

        public RabbitMqWrapper(IChannel channel)
        {
            _channel = channel;
            _retryPolicy = new RetryPolicy();
        }

        public async Task Publish<T>(string routingKey, T message)
        {
            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            var rand = new Random();

            try
            {
                if(rand.Next(10) % 2 == 0)
                {
                    throw new Exception("Connection/channel/config issues happend");
                }

                await _channel.BasicPublishAsync(Exchange.mainExchange, routingKey, body);
            }
            catch (Exception)
            {
                await _retryPolicy.ExecuteAsync(async () =>
                {
                    Console.WriteLine("Reconnecting to RabbitMq");
                    await Task.Delay(500);

                    await _channel.BasicPublishAsync(Exchange.mainExchange, routingKey, body);

                    return true;
                });
            }

        }

        public async Task Consume<T>()
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);

            var rand = new Random();

            consumer.ReceivedAsync += async (model, eventArgs) =>
            {
                var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

                try
                {
                    if (rand.Next(10) % 2 == 0)
                    {
                        throw new Exception("Connection/channel/config/deserialization issues happend");
                    }

                    var message = JsonSerializer.Deserialize<T>(json);
                    Console.WriteLine("Processing a consumed message...");
                }
                catch (Exception)
                {
                    bool success = await _retryPolicy.ExecuteAsync(async () =>
                    {
                        Console.WriteLine("Fixing issues with RabbitMq");
                        Console.WriteLine("Processing a consumed message...");
                        await Task.Delay(500);

                        // Simulate random failures
                        var isFixed = rand.Next(10) % 2 == 0;

                        if (isFixed)
                        {
                            var message = JsonSerializer.Deserialize<T>(json);
                            await _channel.BasicAckAsync(eventArgs.DeliveryTag, false);
                        }

                        return isFixed;
                    });

                    if (!success)
                    {
                        Console.WriteLine("Failed to process after retries → sending to retry queue");

                        await _channel.BasicPublishAsync(Exchange.retryExchange, "", eventArgs.Body.ToArray());
                        await _channel.BasicAckAsync(eventArgs.DeliveryTag, false);
                    }
                }                
            };

            await _channel.BasicConsumeAsync(Exchange.mainExchange, false, consumer);
        }
    }
}
