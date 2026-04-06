using RabbitMQ.Client;

namespace RabbitMqSetup.Common
{
    public class RabbitMqChannel
    {
        public async Task<IChannel> GetChannel()
        {
            var factory = new ConnectionFactory();

            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync(new CreateChannelOptions(true, true));

            await channel.ExchangeDeclareAsync(Exchange.mainExchange, ExchangeType.Direct);
            await channel.QueueDeclareAsync(Queue.mainQueue, false, false, false);
            await channel.QueueBindAsync(Queue.mainQueue, Exchange.mainExchange, "");

            await channel.ExchangeDeclareAsync(Exchange.retryExchange, ExchangeType.Direct);
            await channel.QueueDeclareAsync(Queue.retryQueue, false, false, false);
            await channel.QueueBindAsync(Queue.retryQueue, Exchange.retryExchange, "");

            await channel.ExchangeDeclareAsync(Exchange.dlqExchange, ExchangeType.Direct);
            await channel.QueueDeclareAsync(Queue.dlQueue, false, false, false);
            await channel.QueueBindAsync(Queue.dlQueue, Exchange.dlqExchange, "");

            return channel;
        }
    }
}
