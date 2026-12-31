# BÀI KIỂM TRA SỐ 2 – ĐỀ 09

**Sinh viên:** Chu Thị Thảo  
**Mã sinh viên:** dtc245200040  
**Lớp:** CNTTK23C  
**Nội dung:** Xây dựng hệ thống chuẩn bị phòng thi sử dụng gRPC và RabbitMQ.

## 1. Giới thiệu

Hệ thống chuẩn bị phòng thi được xây dựng theo mô hình Client – Server – Worker, sử dụng gRPC để trao đổi dữ liệu giữa Client và Server, RabbitMQ để truyền thông điệp bất đồng bộ từ Server đến Worker.

Khi người dùng gửi yêu cầu chuẩn bị phòng thi, Server kiểm tra dữ liệu, tạo mã phiếu và gửi thông điệp JSON vào RabbitMQ. Worker nhận thông điệp, kiểm tra dữ liệu và xác nhận xử lý bằng ACK hoặc từ chối bằng NACK.

## 2. Công nghệ sử dụng

- .NET 10 SDK.
- C#.
- gRPC và Protocol Buffers.
- RabbitMQ.Client 7.1.2.
- RabbitMQ Management.
- JSON.
- Visual Studio Code.
- Docker Desktop.

## 3. Cấu trúc dự án

```text
Test02Starter/
├── Client/
│   ├── Client.csproj
│   └── Program.cs
├── Contracts/
│   └── Protos/
│       └── exam.proto
├── Server/
│   ├── Server.csproj
│   └── Program.cs
├── Worker/
│   ├── Worker.csproj
│   └── Program.cs
├── Evidence/
├── offline-feed/
├── NuGet.Config
├── README.md
└── Test02Starter.slnx
```

## 4. Chức năng đã thực hiện

### 4.1. Client

- Nhập mã phòng thi.
- Nhập số lượng bàn cần chuẩn bị.
- Gửi yêu cầu đến Server thông qua gRPC.
- Nhận và hiển thị mã phiếu khi xử lý thành công.
- Xử lý lỗi dữ liệu không hợp lệ.
- Thiết lập thời gian chờ tối đa 3 giây cho yêu cầu gRPC.

### 4.2. Server

- Cung cấp dịch vụ gRPC tại cổng 5001.
- Tiếp nhận yêu cầu từ Client.
- Kiểm tra mã phòng không được để trống.
- Kiểm tra số bàn phải lớn hơn hoặc bằng 1.
- Tạo mã phiếu chuẩn bị phòng thi.
- Chuyển thông tin yêu cầu thành JSON.
- Gửi thông điệp vào RabbitMQ với queue `exam.rooms`.

### 4.3. Worker

- Lắng nghe queue `exam.rooms`.
- Nhận thông điệp JSON từ RabbitMQ.
- Kiểm tra mã phiếu, mã phòng và số lượng bàn.
- Hiển thị thông tin phiếu chuẩn bị phòng thi.
- Sử dụng ACK khi xử lý thành công.
- Sử dụng NACK với `requeue: false` khi dữ liệu JSON không hợp lệ.

## 5. Hợp đồng gRPC

File hợp đồng: `Contracts/Protos/exam.proto`.

Service được sử dụng:

- `ExamPreparation`
- RPC: `PrepareExamRoom`

Dữ liệu yêu cầu gồm:
- `room_code`: Mã phòng thi.
- `table_count`: Số lượng bàn.

Dữ liệu phản hồi gồm:
- `ticket_code`: Mã phiếu chuẩn bị phòng thi.

## 6. Cài đặt và chạy chương trình

### 6.1. Yêu cầu môi trường

- Đã cài đặt .NET 10 SDK.
- Đã cài đặt Docker Desktop.
- RabbitMQ đang chạy tại `localhost:5672`.

Nếu đã có container RabbitMQ tên `rabbitmq` nhưng đang dừng, có thể khởi động bằng:

```powershell
docker start rabbitmq
```

### 6.2. Khôi phục và biên dịch

Mở PowerShell tại thư mục chứa file `Test02Starter.slnx`, chạy:

```powershell
dotnet restore .\Test02Starter.slnx
dotnet build .\Test02Starter.slnx --no-restore
```

Dự án sử dụng thư mục `offline-feed` đi kèm thông qua cấu hình trong `NuGet.Config`.

### 6.3. Chạy Server

Mở Terminal thứ nhất:

```powershell
dotnet run --project .\Server\Server.csproj
```

Server sử dụng địa chỉ `localhost:5001`.

### 6.4. Chạy Worker

Mở Terminal thứ hai:

```powershell
dotnet run --project .\Worker\Worker.csproj
```

Worker bắt đầu lắng nghe queue `exam.rooms`.

### 6.5. Chạy Client

Mở Terminal thứ ba:

```powershell
dotnet run --project .\Client\Client.csproj
```

Nhập thông tin kiểm thử:

```text
Nhap ma phong: A101
Nhap so ban: 30
```

Nếu thành công, Client hiển thị mã phiếu và Worker nhận được thông điệp tương ứng.

## 7. Kết quả kiểm thử

| STT | Trường hợp kiểm thử | Dữ liệu | Kết quả mong đợi |
|---|---|---|---|
| 1 | Dữ liệu hợp lệ | A101, 30 | Tạo mã phiếu và gửi vào RabbitMQ |
| 2 | Mã phòng để trống | Rỗng, 30 | Trả về lỗi InvalidArgument |
| 3 | Số bàn bằng 0 | A101, 0 | Trả về lỗi InvalidArgument |
| 4 | Số bàn không phải số nguyên | A101, abc | Client thông báo dữ liệu không hợp lệ |

Kết quả chạy thực tế đã xác nhận:
- Client gửi yêu cầu chuẩn bị phòng thi thành công.
- Server tạo mã phiếu và publish JSON vào queue `exam.rooms`.
- Worker nhận thông điệp và hiển thị thông tin phòng thi.
- Worker ACK khi xử lý thành công.
- Các trường hợp mã phòng trống và số bàn bằng 0 được Server từ chối.

## 8. Ảnh minh chứng

Các ảnh minh chứng được lưu trong thư mục `Evidence`:

```text
Evidence/
├── Anh01_Docker_RabbitMQ.png
├── Anh02_Server_Worker_Client_Success.png
├── Anh03_Invalid_RoomCode.png
└── Anh04_Invalid_TableCount.png
```

## 9. Kết luận

Đã xây dựng hệ thống chuẩn bị phòng thi sử dụng gRPC để giao tiếp giữa Client và Server, kết hợp RabbitMQ để truyền thông điệp bất đồng bộ đến Worker.

Hệ thống thực hiện kiểm tra dữ liệu đầu vào, tạo mã phiếu, gửi và nhận thông điệp JSON, đồng thời xử lý xác nhận ACK/NACK.

**Sinh viên thực hiện: Chu Thị Thảo – dtc245200040.**
