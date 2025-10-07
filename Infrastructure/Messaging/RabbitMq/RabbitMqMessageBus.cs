using System.Text.Json;
using RabbitMQ.Client;
using MotorcycleManagementApi.Domain.Events;
using MotorcycleManagementApi.Domain.Services;

namespace MotorcycleManagementApi.Infrastructure.Messaging.RabbitMq;

public class RabbitMqMessageBus : IMessageBus, IDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqMessageBus(RabbitMqOptions options)
    {
        _options = options;
        var factory = new ConnectionFactory
        {
            HostName = options.HostName,
            Port = options.Port,
            UserName = options.UserName,
            Password = options.Password,
            VirtualHost = options.VirtualHost,
            DispatchConsumersAsync = true
        };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(_options.Exchange, ExchangeType.Fanout, durable: true, autoDelete: false);
    }

    public Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : IDomainEvent
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(@event, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        var props = _channel.CreateBasicProperties();
        props.ContentType = "application/json";
        props.DeliveryMode = 2;
        _channel.BasicPublish(_options.Exchange, routingKey: string.Empty, basicProperties: props, body: body);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        try { _channel?.Close(); } catch { }
        try { _channel?.Dispose(); } catch { }
        try { _connection?.Close(); } catch { }
        try { _connection?.Dispose(); } catch { }
    }
}
