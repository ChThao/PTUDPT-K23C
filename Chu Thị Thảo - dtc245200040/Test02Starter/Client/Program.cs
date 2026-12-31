
using ExamRoom.Grpc;
using Grpc.Core;
using Grpc.Net.Client;

Console.WriteLine("====================================");
Console.WriteLine("     HE THONG CHUAN BI PHONG THI");
Console.WriteLine("====================================");

Console.Write("Nhap ma phong: ");
string roomCode = Console.ReadLine() ?? "";

Console.Write("Nhap so ban: ");
string input = Console.ReadLine() ?? "";

if (!int.TryParse(input, out int tableCount))
{
    Console.WriteLine("Loi: So ban phai la so nguyen.");
    return;
}

using var channel =
    GrpcChannel.ForAddress("http://localhost:5001");

var client = new ExamPreparation.ExamPreparationClient(channel);

var request = new PrepareExamRoomRequest
{
    RoomCode = roomCode,
    TableCount = tableCount
};

try
{
    var reply = await client.PrepareExamRoomAsync(
        request,
        deadline: DateTime.UtcNow.AddSeconds(3));

    Console.WriteLine();
    Console.WriteLine("CHUAN BI PHONG THI THANH CONG!");
    Console.WriteLine("Ma phieu: " + reply.TicketCode);
}
catch (RpcException ex)
{
    if (ex.StatusCode == StatusCode.DeadlineExceeded)
    {
        Console.WriteLine("Loi: Yeu cau da het thoi gian cho (3 giay).");
    }
    else if (ex.StatusCode == StatusCode.InvalidArgument)
    {
        Console.WriteLine("Loi du lieu: " + ex.Status.Detail);
    }
    else
    {
        Console.WriteLine($"Loi gRPC: {ex.StatusCode} - {ex.Status.Detail}");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Loi ket noi: " + ex.Message);
}
