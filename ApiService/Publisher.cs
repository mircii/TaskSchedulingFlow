using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

public class TaskPublisher : IAsyncDisposable
{
    private const string ExchangeName = "tasks";
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly IBasicProperties _properties;

    private TaskPublisher(IConnection connection, IChannel channel)
    {
        _connection = connection;
        _channel = channel;
        _properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };
        Console.WriteLine("[*] TaskPublisher initialized.");
    }

    public static async Task<TaskPublisher> CreateAsync()
    {
        var factory = new ConnectionFactory 
        { 
            HostName = "localhost",
            ClientProvidedName = "task-api"
        };

        Console.WriteLine("[*] Connecting to RabbitMQ...");
        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();
        Console.WriteLine("[*] Connection and channel established.");

        await channel.ExchangeDeclareAsync(
            exchange: ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false
        );
        Console.WriteLine($"[*] Exchange '{ExchangeName}' declared.");

        return new TaskPublisher(connection, channel);
    }

    public async Task ScheduleTaskAsync(string taskId)
    {
        Console.WriteLine($"[*] Scheduling task {taskId}...");
        var message = JsonSerializer.Serialize(new { TaskId = taskId, IsRunning = true });
        await PublishMessageAsync(message);
        Console.WriteLine($"[x] Task {taskId} scheduled message published.");
    }

    public async Task UnscheduleTaskAsync(string taskId)
    {
        Console.WriteLine($"[*] Unscheduling task {taskId}...");
        var message = JsonSerializer.Serialize(new { TaskId = taskId, IsRunning = false });
        await PublishMessageAsync(message);
        Console.WriteLine($"[x] Task {taskId} unscheduled message published.");
    }

    private async Task PublishMessageAsync(string message)
    {
        var body = Encoding.UTF8.GetBytes(message);

        await _channel.BasicPublishAsync(
            exchange: ExchangeName,
            routingKey: "task.state",
            body: body
        );
        Console.WriteLine($"[>] Published message to exchange '{ExchangeName}': {message}");
        await Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        Console.WriteLine("[*] Disposing TaskPublisher...");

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
    }
}
