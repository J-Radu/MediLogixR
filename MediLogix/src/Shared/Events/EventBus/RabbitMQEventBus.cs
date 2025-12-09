using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MediLogix.src.Shared.Events.EventBus;


public class RabbitMqEventBus : IEventBus, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _exchangeName;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMqEventBus> _logger;
    private readonly Dictionary<string, List<Type>> _eventHandlers = new();

    public RabbitMqEventBus(
        string hostname,
        int port,
        string username,
        string password,
        string exchangeName,
        IServiceProvider serviceProvider,
        ILogger<RabbitMqEventBus> logger)
    {
        _exchangeName = exchangeName;
        _serviceProvider = serviceProvider;
        _logger = logger;

        var factory = new ConnectionFactory
        {
            HostName = hostname,
            Port = port,
            UserName = username,
            Password = password,
            DispatchConsumersAsync = true
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(
            exchange: _exchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);

        _logger.LogInformation("RabbitMQ Event Bus initialized. Exchange: {ExchangeName}", _exchangeName);
    }


    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
    {
        var eventName = @event.EventType;
        var message = JsonConvert.SerializeObject(@event);
        var body = Encoding.UTF8.GetBytes(message);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.ContentType = "application/json";
        properties.Type = eventName;

        _channel.BasicPublish(
            exchange: _exchangeName,
            routingKey: eventName,
            basicProperties: properties,
            body: body);

        _logger.LogInformation(
            "Published integration event: {EventType} | EventId: {EventId}",
            eventName,
            @event.EventId);

        await Task.CompletedTask;
    }


    public void Subscribe<TEvent, THandler>()
        where TEvent : IIntegrationEvent
        where THandler : IIntegrationEventHandler<TEvent>
    {
        var eventName = typeof(TEvent).Name;

        if (!_eventHandlers.ContainsKey(eventName))
        {
            _eventHandlers[eventName] = new List<Type>();

            var queueName = $"medilogix.{eventName}";

            _channel.QueueDeclare(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            _channel.QueueBind(
                queue: queueName,
                exchange: _exchangeName,
                routingKey: eventName);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var @event = JsonConvert.DeserializeObject<TEvent>(message);

                    _logger.LogInformation(
                        "Received integration event: {EventType} | EventId: {EventId}",
                        eventName,
                        @event?.EventId);

                    using var scope = _serviceProvider.CreateScope();
                    var handler = scope.ServiceProvider.GetRequiredService<THandler>();

                    await handler.Handle(@event!, CancellationToken.None);

                    _channel.BasicAck(ea.DeliveryTag, multiple: false);

                    _logger.LogInformation(
                        "Successfully processed integration event: {EventType}",
                        eventName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error processing integration event: {EventType}",
                        eventName);

                    _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
                }
            };

            _channel.BasicConsume(
                queue: queueName,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation(
                "Subscribed to integration event: {EventType} with handler: {HandlerType}",
                eventName,
                typeof(THandler).Name);
        }

        _eventHandlers[eventName].Add(typeof(THandler));
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        _logger.LogInformation("RabbitMQ Event Bus disposed");
    }
}
