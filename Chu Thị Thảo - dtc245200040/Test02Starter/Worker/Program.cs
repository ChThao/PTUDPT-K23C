
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<ExamRoomWorker>();

using var host = builder.Build();

Console.WriteLine("================================");
Console.WriteLine("       EXAM ROOM WORKER");
Console.WriteLine("================================");

await host.RunAsync();

public class ExamRoomWorker : BackgroundService
{
    private const string QueueName = "exam.rooms";

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            string json = Encoding.UTF8.GetString(
                ea.Body.ToArray());

            try
            {
                var message =
                    JsonSerializer.Deserialize<ExamRoomMessage>(json);

                if (message == null ||
                    string.IsNullOrWhiteSpace(message.TicketCode) ||
                    string.IsNullOrWhiteSpace(message.RoomCode) ||
                    message.TableCount < 1)
                {
                    throw new JsonException(
                        "Du lieu JSON khong hop le.");
                }

                Console.WriteLine("--------------------------------");
                Console.WriteLine("[NHAN PHIEU]");
                Console.WriteLine($"Ma phieu: {message.TicketCode}");
                Console.WriteLine($"Ma phong: {message.RoomCode}");
                Console.WriteLine($"So ban: {message.TableCount}");

                await channel.BasicAckAsync(
                    ea.DeliveryTag,
                    multiple: false);

                Console.WriteLine("[ACK] Xu ly thanh cong.");
            }
            catch (JsonException ex)
            {
                Console.WriteLine("[JSON ERROR] " + ex.Message);

                await channel.BasicNackAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    requeue: false);

                Console.WriteLine("[NACK] Tu choi thong diep.");
            }
        };

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer);

        Console.WriteLine(
            $"Worker dang lang nghe queue: {QueueName}");

        try
        {
            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Worker dang dung...");
        }
    }
}

public class ExamRoomMessage
{
    public string TicketCode { get; set; } = "";
    public string RoomCode { get; set; } = "";
    public int TableCount { get; set; }
}
