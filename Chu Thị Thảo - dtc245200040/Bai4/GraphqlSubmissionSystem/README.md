# BÀI 4 – GRAPHQL SUBMISSION SYSTEM

**Sinh viên:** Chu Thị Thảo  
**MSSV:** dtc245200040  
**Lớp:** CNTTK23C  
**Học phần:** Phát triển ứng dụng phân tán

---

## 1. Giới thiệu

GraphqlSubmissionSystem là ứng dụng minh họa cách xây dựng và sử dụng GraphQL API bằng ASP.NET Core và C#.

Hệ thống gồm hai thành phần:

- **Submission.GraphqlApi:** Cung cấp API GraphQL để truy vấn danh sách bài tập.
- **Submission.GraphqlClient:** Gửi truy vấn GraphQL thông qua HTTP POST và hiển thị kết quả trả về.

Ứng dụng sử dụng dữ liệu mẫu trong bộ nhớ, không yêu cầu kết nối cơ sở dữ liệu.

## 2. Công nghệ sử dụng

| Công nghệ | Mục đích |
|---|---|
| C# | Ngôn ngữ lập trình |
| .NET 10 | Nền tảng phát triển |
| ASP.NET Core Minimal API | Xây dựng HTTP API |
| GraphQL | Ngôn ngữ truy vấn dữ liệu |
| HttpClient | Gửi HTTP request từ Client |
| System.Text.Json | Xử lý dữ liệu JSON |
| Visual Studio Code | Môi trường phát triển |
| REST Client | Kiểm thử HTTP request |

## 3. Cấu trúc thư mục

```text
GraphqlSubmissionSystem/
│
├── GraphqlSubmissionSystem.slnx
├── README.md
├── requests.http
│
└── src/
    ├── Submission.GraphqlApi/
    │   ├── Data/
    │   │   └── AssignmentData.cs
    │   ├── Graphql/
    │   │   └── SimpleGraphqlExecutor.cs
    │   ├── Models/
    │   │   └── Models.cs
    │   ├── Program.cs
    │   └── Submission.GraphqlApi.csproj
    │
    └── Submission.GraphqlClient/
        ├── Program.cs
        └── Submission.GraphqlClient.csproj
```

## 4. Mô hình dữ liệu

### 4.1. Assignment

Đại diện cho một bài tập trong hệ thống.

Các thuộc tính:

- `Id`: Mã bài tập.
- `Title`: Tiêu đề bài tập.
- `Description`: Mô tả bài tập.
- `DueDate`: Ngày hết hạn.
- `IsOpen`: Trạng thái mở hoặc đóng bài tập.
- `Submissions`: Danh sách lượt nộp bài.

### 4.2. Submission

Đại diện cho một lượt nộp bài.

Các thuộc tính:

- `StudentCode`: Mã sinh viên.
- `Status`: Trạng thái lượt nộp.

### 4.3. Dữ liệu mẫu

| ID | Tên bài tập | IsOpen | Số lượt nộp |
|---:|---|---|---:|
| 1 | Bai tap REST API | true | 2 |
| 2 | Bai tap SignalR | true | 1 |
| 3 | Bai tap GraphQL | false | 0 |

Dữ liệu được khởi tạo tại `AssignmentData.cs`.

## 5. GraphQL API

### 5.1. Địa chỉ API

```text
http://localhost:5000
```

### 5.2. Các endpoint

| Phương thức | Đường dẫn | Chức năng |
|---|---|---|
| GET | `/` | Kiểm tra trạng thái dịch vụ |
| POST | `/graphql` | Thực hiện truy vấn GraphQL |

### 5.3. Các trường GraphQL được hỗ trợ

| Trường | Kiểu dữ liệu | Ý nghĩa |
|---|---|---|
| `id` | Integer | Mã bài tập |
| `title` | String | Tiêu đề |
| `description` | String | Mô tả |
| `dueDate` | String | Ngày hết hạn, định dạng yyyy-MM-dd |
| `isOpen` | Boolean | Trạng thái mở bài tập |
| `submissionCount` | Integer | Tổng số lượt nộp bài |

### 5.4. Ví dụ truy vấn rút gọn

```graphql
query {
    assignments {
        id
        title
    }
}
```

Truy vấn chỉ lấy mã và tiêu đề bài tập.

### 5.5. Ví dụ truy vấn đầy đủ

```graphql
query {
    assignments {
        id
        title
        description
        dueDate
        isOpen
        submissionCount
    }
}
```

Truy vấn lấy đầy đủ sáu trường dữ liệu được hỗ trợ.

## 6. Cơ chế xử lý GraphQL

Hệ thống sử dụng lớp `SimpleGraphqlExecutor` để xử lý truy vấn.

Quá trình xử lý gồm:

1. Nhận chuỗi truy vấn GraphQL từ Client.
2. Kiểm tra truy vấn có rỗng hay không.
3. Kiểm tra truy vấn có cấu trúc `assignments { ... }` hay không.
4. Phân tích danh sách trường được yêu cầu.
5. Kiểm tra từng trường có nằm trong danh sách hỗ trợ hay không.
6. Lấy dữ liệu tương ứng từ danh sách Assignment.
7. Tạo kết quả JSON và trả về Client.

Các trường dữ liệu được kiểm tra phân biệt chữ hoa và chữ thường.

Lưu ý: `SimpleGraphqlExecutor` là bộ xử lý GraphQL đơn giản phục vụ bài tập, không phải một GraphQL engine đầy đủ theo đặc tả GraphQL.

## 7. Xử lý lỗi

Hệ thống sử dụng HTTP 400 Bad Request đối với các truy vấn không hợp lệ.

| Trường hợp | Thông báo lỗi | HTTP Status |
|---|---|---:|
| Truy vấn rỗng | Truy van GraphQL khong duoc rong. | 400 |
| Sai cấu trúc | Truy van can co dang: query { assignments { id title } }. | 400 |
| Trường không hỗ trợ | Truong khong ho tro: score. | 400 |
| Không có trường dữ liệu | Truy van can co dang: query { assignments { id title } }. | 400 |

Ví dụ truy vấn không hợp lệ:

```graphql
query {
    assignments {
        id
        score
    }
}
```

Kết quả trả về:

```json
{
    "hasErrors": true,
    "data": null,
    "errors": [
        "Truong khong ho tro: score."
    ]
}
```

## 8. GraphQL Client

Client được xây dựng bằng C# và sử dụng `HttpClient` để gửi HTTP POST đến endpoint `/graphql`.

Chương trình kiểm tra ba loại truy vấn:

- Truy vấn rút gọn: lấy `id`, `title`.
- Truy vấn đầy đủ: lấy cả sáu trường dữ liệu.
- Truy vấn không hợp lệ: sử dụng trường `score`.

Kết quả kiểm thử thực tế:

| Loại truy vấn | HTTP Status | Kết quả |
|---|---:|---|
| Truy vấn rút gọn | 200 | Thành công |
| Truy vấn đầy đủ | 200 | Thành công |
| Truy vấn có trường score | 400 | Bị từ chối đúng cách |

## 9. Hướng dẫn chạy chương trình

### 9.1. Yêu cầu môi trường

- Windows.
- .NET SDK 10.
- Visual Studio Code.

### 9.2. Build Solution

Mở PowerShell tại thư mục `GraphqlSubmissionSystem`:

```powershell
dotnet build
```

### 9.3. Chạy GraphQL API

Mở Terminal thứ nhất:

```powershell
dotnet run --project .\src\Submission.GraphqlApi --urls http://localhost:5000
```

Khi chạy thành công, API lắng nghe tại:

```text
http://localhost:5000
```

### 9.4. Chạy GraphQL Client

Mở Terminal thứ hai:

```powershell
dotnet run --project .\src\Submission.GraphqlClient
```

Client sẽ gửi ba truy vấn và hiển thị kết quả tương ứng.

### 9.5. Kiểm thử bằng requests.http

Mở file `requests.http` bằng Visual Studio Code.

Cài extension REST Client nếu chưa có, sau đó nhấn `Send Request` để thực hiện từng trường hợp kiểm thử.

## 10. So sánh REST API và GraphQL

| Tiêu chí | REST API | GraphQL |
|---|---|---|
| Cách truy vấn | Thông qua endpoint và phương thức HTTP | Thông qua truy vấn GraphQL |
| Lựa chọn trường dữ liệu | Thường được xác định bởi endpoint | Client lựa chọn các trường cần lấy |
| Lấy dữ liệu | Có thể cần nhiều endpoint | Có thể truy vấn nhiều trường trong một request |
| Phản hồi | Theo cấu trúc endpoint | Theo cấu trúc truy vấn |
| Kiểm tra dữ liệu | Theo hợp đồng API | Theo các trường GraphQL được hỗ trợ |

Trong bài tập này, GraphQL cho phép Client chỉ yêu cầu `id`, `title` khi không cần các thông tin còn lại. Khi cần thông tin chi tiết, Client có thể yêu cầu đầy đủ sáu trường.

## 11. Các câu hỏi thiết kế

### Câu 1. Vì sao sử dụng GraphQL thay vì chỉ sử dụng REST API?

GraphQL cho phép Client chủ động lựa chọn các trường dữ liệu cần lấy. Điều này giúp hạn chế việc nhận những trường không cần thiết và linh hoạt hơn khi xây dựng các màn hình có nhu cầu dữ liệu khác nhau.

### Câu 2. Vì sao sử dụng POST `/graphql`?

POST cho phép Client gửi truy vấn GraphQL trong phần thân HTTP request dưới dạng JSON. Server nhận nội dung truy vấn, xử lý và trả kết quả dưới dạng JSON.

### Câu 3. Resolver hoặc bộ xử lý truy vấn có nhiệm vụ gì?

`SimpleGraphqlExecutor` đảm nhận việc kiểm tra truy vấn, xác định các trường được yêu cầu, lấy dữ liệu từ danh sách Assignment và tạo kết quả trả về.

### Câu 4. Trường `dueDate` và `submissionCount` được xử lý như thế nào?

- `dueDate` được chuyển thành chuỗi có định dạng `yyyy-MM-dd`.
- `submissionCount` được tính bằng số phần tử trong danh sách `Submissions` của mỗi Assignment.

### Câu 5. Hệ thống xử lý truy vấn không hợp lệ như thế nào?

Hệ thống kiểm tra truy vấn rỗng, cấu trúc truy vấn và danh sách trường được hỗ trợ. Nếu phát hiện lỗi, Executor trả về kết quả có `HasErrors = true`; endpoint `/graphql` chuyển kết quả đó thành HTTP 400 Bad Request.

## 12. Break Tests – Kiểm thử phá vỡ

| STT | Trường hợp kiểm thử | Kết quả mong đợi | Kết quả thực tế |
|---:|---|---|---|
| 1 | Truy vấn rỗng | HTTP 400 | HTTP 400 |
| 2 | Truy vấn thiếu assignments | HTTP 400 | HTTP 400 |
| 3 | Truy vấn trường score | HTTP 400 | HTTP 400 |
| 4 | Truy vấn không có trường dữ liệu | HTTP 400 | HTTP 400 |
| 5 | Truy vấn rút gọn hợp lệ | HTTP 200 | HTTP 200 |
| 6 | Truy vấn đầy đủ hợp lệ | HTTP 200 | HTTP 200 |

## 13. Kết luận

Qua bài tập, sinh viên đã xây dựng được một hệ thống GraphQL đơn giản bằng ASP.NET Core và C#.

Các nội dung đã thực hiện:

- Xây dựng mô hình Assignment và Submission.
- Tạo dữ liệu mẫu.
- Xây dựng GraphQL Executor.
- Xây dựng endpoint GET `/` và POST `/graphql`.
- Kiểm tra truy vấn hợp lệ và không hợp lệ.
- Xây dựng Client sử dụng HttpClient.
- Kiểm thử API bằng PowerShell và REST Client.
- Xây dựng bộ kiểm thử trong `requests.http`.

Hệ thống đã được build thành công và các truy vấn đã được kiểm tra với kết quả HTTP 200 hoặc HTTP 400 theo đúng trường hợp.

---

**Sinh viên thực hiện:** Chu Thị Thảo  
**MSSV:** dtc245200040
