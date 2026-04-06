namespace RabbitMqSetup.Common
{
    public static class Exchange
    {
        public const string mainExchange = "main-exchange";
        public const string retryExchange = "retry-exchange";
        public const string dlqExchange = "dead-letter-exchange";
    }
}
