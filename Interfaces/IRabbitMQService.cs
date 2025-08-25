using CryptoArbitrageManager.RabbitMQ.Models;

namespace CryptoArbitrageManager.RabbitMQ.Interfaces;

public interface IRabbitMQService
{
    Task SendMessageAsync(
        string queue,
        object message,
        RabbitMQDeclareModel declareModel,
        RabbitMQBasicPublish basicPublish);

    Task SendMessageAsync(
        string queue,
        string message,
        RabbitMQDeclareModel declareModel,
        RabbitMQBasicPublish basicPublish);
}