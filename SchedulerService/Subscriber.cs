using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

public class TaskSchedulerConsumer : BackgroundService
{
    private const string ExchangeName = "tasks";
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly IBasicProperties _properties;
    private readonly InMemoryTaskStore _store;

    public TaskSchedulerConsumer(InMemoryTaskStore store)
    {
        _store = store;
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            ClientProvidedName = "task-consumer"
        };

        Console.WriteLine("[*] Connecting to RabbitMQ as consumer...");
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        Console.WriteLine("[*] Consumer connection and channel created.");

        _channel.ExchangeDeclareAsync(
            exchange: ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false
        ).GetAwaiter().GetResult();
        Console.WriteLine($"[*] Exchange '{ExchangeName}' declared.");

        var queueName = "task-processing-queue";
        _channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        ).GetAwaiter().GetResult();
        Console.WriteLine($"[*] Queue '{queueName}' declared.");

        _channel.QueueBindAsync(
            queue: queueName,
            exchange: ExchangeName,
            routingKey: "task.state"
        ).GetAwaiter().GetResult();
        Console.WriteLine("[*] Queue bound to exchange with routing key 'task.state'.");


        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            Console.WriteLine($"[>] Message received: {message}");

            var data = JsonSerializer.Deserialize<ScheduleMessage>(message);

            if (data?.TaskId != null)
            {
                Console.WriteLine($"[*] Processing task: {data.TaskId}, IsRunning = {data.IsRunning}");
                _store.SetRunning(data.TaskId, data.IsRunning);
                Console.WriteLine($"[x] Task {data.TaskId} updated in store.");
                await _channel.BasicAckAsync(ea.DeliveryTag, false);
                Console.WriteLine("[√] Acknowledged message.");
            }
            else
            {
                Console.WriteLine("[!] Invalid message payload received.");
            }
        };

        _channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer
        ).GetAwaiter().GetResult();
        Console.WriteLine("[*] Consumer is now listening for messages.");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;

    public override async void Dispose()
    {
        Console.WriteLine("[*] Disposing TaskSchedulerConsumer...");

        if (_channel is not null)
        {
            await _channel.CloseAsync();
            await _channel.DisposeAsync();
            Console.WriteLine("[*] Channel closed.");
        }

        if (_connection is not null)
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
            Console.WriteLine("[*] Connection closed.");
        }

        base.Dispose();
    }
}

public record ScheduleMessage
{
    public string? TaskId { get; init; }
    public bool IsRunning { get; init; }
}
