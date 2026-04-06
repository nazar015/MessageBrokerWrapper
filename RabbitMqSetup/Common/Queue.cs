namespace RabbitMqSetup.Common
{
    public static class Queue
    {
        public const string mainQueue = "main-queue";
        public const string retryQueue = "retry-queue";
        public const string dlQueue = "dead-letter-queue";
    }
}
