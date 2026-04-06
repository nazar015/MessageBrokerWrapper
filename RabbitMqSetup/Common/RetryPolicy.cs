namespace RabbitMqSetup.Common
{
    public class RetryPolicy
    {
        public int MaxRetries { get; } = 3;
        public TimeSpan DelayBetweenRetries { get; } = TimeSpan.FromMinutes(1);

        public async Task<bool> ExecuteAsync(Func<Task<bool>> actionOnFail)
        {
            for (int i = 0; i < MaxRetries; i++)
            {
                if (await actionOnFail())
                    return true;

                await Task.Delay(DelayBetweenRetries);
            }

            return false;
        }
    }
}
