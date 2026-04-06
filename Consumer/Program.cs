using RabbitMqSetup.Common;
using RabbitMqSetup.Implementations;
using RabbitMqSetup.Models;

var channelCreator = new RabbitMqChannel();
var channel = await channelCreator.GetChannel();

var wrapper = new RabbitMqWrapper(channel);

for (int i = 0; i < 10; i++)
{
    await wrapper.Consume<Message>();
}

Console.ReadLine();

