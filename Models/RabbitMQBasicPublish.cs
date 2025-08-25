namespace CryptoArbitrageManager.RabbitMQ.Models;

public class RabbitMQBasicPublish
{
    public string Exchange { get; set; } = default!;
    public string RoutingKey { get; set; } = default!;
}