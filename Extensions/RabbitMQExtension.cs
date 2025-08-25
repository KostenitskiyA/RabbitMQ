using CryptoArbitrageManager.RabbitMQ.Interfaces;
using CryptoArbitrageManager.RabbitMQ.Models;
using CryptoArbitrageManager.RabbitMQ.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CryptoArbitrageManager.RabbitMQ.Extensions;

public static class AddRabbitMQExtensions
{
    public static IServiceCollection AddRabbitMQService(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(nameof(RabbitMQOptions));
        if (section is null)
            throw new Exception($"{nameof(RabbitMQOptions)} section not found");

        services.Configure<RabbitMQOptions>(section);
        services.AddScoped<IRabbitMQService, RabbitMQService>();

        return services;
    }
}