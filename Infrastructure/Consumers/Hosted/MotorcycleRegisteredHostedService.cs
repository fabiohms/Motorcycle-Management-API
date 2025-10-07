using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using MotorcycleManagementApi.Domain.Events;
using MotorcycleManagementApi.Infrastructure.Consumers;
using MotorcycleManagementApi.Infrastructure.Messaging.RabbitMq;

namespace MotorcycleManagementApi.Infrastructure.Consumers.Hosted;

public class MotorcycleRegisteredHostedService : BackgroundService
{
    private readonly ILogger<MotorcycleRegisteredHostedService> _logger;
    private readonly RabbitMqOptions _options;
    private readonly IServiceScopeFactory _scopeFactory;

    private IConnection? _connection;
    private IModel? _channel;
    private string? _queueName;

    public MotorcycleRegisteredHostedService(
        ILogger<MotorcycleRegisteredHostedService> logger,
        RabbitMqOptions options,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _options = options;
        _scopeFactory = scopeFactory;
    }

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting RabbitMQ consumer for MotorcycleRegistered events...");

            var factory = new ConnectionFactory
            {
                HostName = _options.HostName,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password,
                VirtualHost = _options.VirtualHost,
                DispatchConsumersAsync = true
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.ExchangeDeclare(_options.Exchange, ExchangeType.Fanout, durable: true);

            var queue = _channel.QueueDeclare(queue: string.Empty, durable: false, exclusive: true, autoDelete: true, arguments: null);
            _queueName = queue.QueueName;
            _channel.QueueBind(_queueName, _options.Exchange, routingKey: string.Empty);

            _logger.LogInformation("RabbitMQ consumer connected. Queue: {QueueName}, Exchange: {Exchange}", _queueName, _options.Exchange);

            return base.StartAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start RabbitMQ consumer");
            throw;
        }
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_channel is null || string.IsNullOrEmpty(_queueName))
            throw new InvalidOperationException("Channel not initialized.");

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                _logger.LogInformation("Received message: {Message}", json);

                var evt = JsonSerializer.Deserialize<MotorcycleRegistered>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                if (evt is not null)
                {
                    _logger.LogInformation("Processing MotorcycleRegistered: Id={Id}, Year={Year}, Model={Model}", evt.MotorcycleId, evt.Year, evt.Model);

                    if (evt.Year == 2024)
                    {
                        _logger.LogInformation("Year is 2024 - storing notification for motorcycle {Id}", evt.MotorcycleId);

                        using var scope = _scopeFactory.CreateScope();
                        var projection = scope.ServiceProvider.GetRequiredService<IMotorcycleRegisteredProjection>();
                        await projection.StoreAsync(evt, stoppingToken);

                        _logger.LogInformation("Notification stored successfully for motorcycle {Id}", evt.MotorcycleId);
                    }
                    else
                    {
                        _logger.LogInformation("Year {Year} is not 2024 - skipping notification", evt.Year);
                    }
                }

                _channel.BasicAck(ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process MotorcycleRegistered message");
                _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        _channel.BasicConsume(_queueName, autoAck: false, consumer: consumer);
        _logger.LogInformation("RabbitMQ consumer started and listening for messages");

        return Task.CompletedTask;
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping RabbitMQ consumer...");
        try { _channel?.Close(); } catch { }
        try { _connection?.Close(); } catch { }
        return base.StopAsync(cancellationToken);
    }
}
