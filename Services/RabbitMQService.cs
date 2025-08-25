using System.Text;
using System.Text.Json;
using CryptoArbitrageManager.RabbitMQ.Interfaces;
using CryptoArbitrageManager.RabbitMQ.Models;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace CryptoArbitrageManager.RabbitMQ.Services;

public class RabbitMQService(IOptions<RabbitMQOptions> options) : IRabbitMQService
{
    private readonly RabbitMQOptions _options = options.Value;

public Task SendMessageAsync(
    string queue,
    object message,
    RabbitMQDeclareModel? declareModel = null,
    RabbitMQBasicPublish? basicPublish = null)
{
    var jsonMessage = JsonSerializer.Serialize(message);

    return SendMessageAsync(jsonMessage, queue, declareModel, basicPublish);
}

public async Task SendMessageAsync(
    string queue,
    string message,
    RabbitMQDeclareModel? declareModel = null,
    RabbitMQBasicPublish? basicPublish = null)
{
    var factory = new ConnectionFactory
    {
        HostName = _options.HostName,
        Port = _options.Port,
        UserName = _options.UserName,
        Password = _options.Password
    };

    var connection = await factory.CreateConnectionAsync();
    var channel = await connection.CreateChannelAsync();

    declareModel ??= new RabbitMQDeclareModel();
    await channel.QueueDeclareAsync(queue,
        declareModel.Durable,
        declareModel.Exclusive,
        declareModel.AutoDelete,
        declareModel.Arguments);

    var props = new BasicProperties
    {
        Expiration = "60000"
    };

    await channel.BasicPublishAsync(
        basicPublish?.Exchange ?? string.Empty,
        basicPublish?.RoutingKey ?? queue,
        true,
        props,
        Encoding.UTF8.GetBytes(message));
}
}