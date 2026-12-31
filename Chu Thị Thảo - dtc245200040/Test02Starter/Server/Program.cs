
using System.Text;
using System.Text.Json;
using ExamRoom.Grpc;
using Grpc.Core;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Cau hinh gRPC HTTP/2
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5001, listenOptions =>
    {
        listenOptions.Protocols =
            Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
    });
});

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<ExamRoomService>();
app.MapGet("/", () => "Exam Room gRPC Server is running");

Console.WriteLine("gRPC Server dang chay tai localhost:5001");

app.Run();

public class ExamRoomService : ExamPreparation.ExamPreparationBase
{
    private const string QueueName = "exam.rooms";

    public override async Task<PrepareExamRoomReply> PrepareExamRoom(
        PrepareExamRoomRequest request,
        ServerCallContext context)
    {
        // Kiem tra du lieu dau vao
        if (string.IsNullOrWhiteSpace(request.RoomCode))
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                "Ma phong khong duoc de trong."));
        }

        if (request.TableCount < 1)
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                "So ban phai lon hon hoac bang 1."));
        }

        // Tao ma phieu
        string ticketCode = "EXAM-" +
            Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

        // Tao thong diep JSON
        var message = new
        {
            TicketCode = ticketCode,
            RoomCode = request.RoomCode.Trim(),
            TableCount = request.TableCount
        };

        string json = JsonSerializer.Serialize(message);

        Console.WriteLine("Thong diep JSON: " + json);

        // Ket noi RabbitMQ
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };

        await using var connection =
            await factory.CreateConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        // Khai bao queue
        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        // Gui JSON vao queue
        var properties = new BasicProperties
        {
            ContentType = "application/json",
            Persistent = true
        };

        byte[] body = Encoding.UTF8.GetBytes(json);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: QueueName,
            mandatory: true,
            basicProperties: properties,
            body: body);

        Console.WriteLine(
            $"Da gui phieu {ticketCode} vao queue {QueueName}");

        return new PrepareExamRoomReply
        {
            TicketCode = ticketCode
        };
    }
}
