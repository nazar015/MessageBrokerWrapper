namespace RabbitMqSetup.Interfaces
{
    public interface IRabbitMqWrapper
    {
        Task Publish<T>(string routingKey, T message);
    }
}
