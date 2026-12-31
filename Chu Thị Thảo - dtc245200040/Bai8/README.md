# Bài 8 – Vận hành hệ thống phân tán (Docker Compose, quan sát và xử lý lỗi)

- **Họ và tên:** Chu Thị Thảo
- **MSSV:** `dtc245200040` (`IdBase = 4000`, mã job / bài nộp bắt đầu từ `4001`)
- **Thư mục bài làm:** `D:\Phát triển UDPT\PTUDPT-K23C\Chu Thị Thảo - dtc245200040\Bai8\`

## 1. Cấu trúc thư mục

- `OpsDemo/` – Hai dịch vụ nhỏ (`WebApi` gọi `BackendWorker` qua HTTP), đã hoàn thành đầy đủ Bước **O1 → O11** và phá thử **PT1**.
- `EduSubmitCompose/` – Chuyển code Bài 7 (`EventDrivenNotificationSystem`, lấy từ commit `c38042c`) sang `.NET 10` (`net10.0`), đã thêm `/health` + `--health` cho 2 API, 4 Dockerfile nhiều giai đoạn, `.dockerignore`, `.env`, `compose.yaml`, `requests.http` (đã `dotnet build` thành công `0 Warning(s), 0 Error(s)`).
- `anh/` – Ảnh minh chứng đã chụp:
  - Hoàn tất: `B1.png`, `B2.png`, `B3.png`, `PT1a.png`, `PT1b.png`
  - Đang chờ Docker Desktop/WSL khởi động lại để chạy và chụp thật: `B4.png`, `B5.png`, `B6.png`, `PT2a.png`, `PT2b.png`, `PT3a.png`, `PT3b.png`, `PT4.png`

## 2. Kết quả Phần 2 – OpsDemo (đã hoàn thành)

### 2.1. Chạy tay hai tiến trình (`B1.png`)
![B1](anh/B1.png)
- `O2-1`: `GET http://localhost:5100/` → `BackendWorker (Bai 8) [dtc245200040] dang chay tren may CHUTHAO.`
- `O2-2`: `GET http://localhost:5100/api/work` → `{"student":"dtc245200040","backend":"CHUTHAO","processId":13492,"calls":1}`
- `O3-1/O3-2`: `GET http://localhost:5000/api/status` → `200 OK`, `"elapsedMs":120`, cả `webapi` và `backend.backend` đều là `CHUTHAO` (hai tiến trình chạy trên cùng máy thật).
- `O3-3`: Tắt `BackendWorker` → `503 Service Unavailable`, `"detail":"Sau 4179 ms. Loi: HttpRequestException"` (lỗi một phần: `WebApi` vẫn sống).

### 2.2. Cấu hình phân lớp (Bước O4)
- `O4-1` (`appsettings.json`): `"runMode":"appsettings.json"`
- `O4-2` (`$env:DEMO_RunMode="bien-moi-truong"`): `"runMode":"bien-moi-truong"`
- `O4-3` (`-- --RunMode=dong-lenh`): `"runMode":"dong-lenh"`
- `O4-4` (log khởi động): `[dtc245200040] WebApi khoi dong. RunMode=dong-lenh, BackendUrl=http://localhost:5100, May=CHUTHAO`

### 2.3. Docker Compose và Health check (`B2.png`)
![B2](anh/B2.png)
- `O8-1`: `backendworker-1 Waiting` → `backendworker-1 Healthy` → `webapi-1 Started`.
- `O8-2`: Cả `opsdemo-dtc245200040-backendworker-1` và `opsdemo-dtc245200040-webapi-1` đều `Up ... (healthy)`.
- `O8-3` (Ca 3): `{"student":"dtc245200040","runMode":"docker-compose","backendUrl":"http://backendworker:8080","machine":"7f92cf0a5ee2"}`.
- `O8-4` (Ca 4): `webapi="7f92cf0a5ee2"`, `backend="03295b307593"`, `processId=1` (hai container = hai tên máy khác nhau).
- `O8-5`: Dừng `backendworker` → `/health` vẫn `Healthy [200]`, `/health/ready` trả `Unhealthy [503]`.

### 2.4. Timeout và Retry (`B3.png`)
![B3](anh/B3.png)
- `O9-1 / O9-2` (Ca 5 `fail × 2` → Ca 6): `200 OK`, `"elapsedMs":2822`, `"calls":3`.
  - `[dtc245200040] Thu lai lan 1 sau 1053 ms. Ly do: HTTP 503`
  - `[dtc245200040] Thu lai lan 2 sau 1420 ms. Ly do: HTTP 503`
  - `[dtc245200040] /api/status OK sau 2821 ms`
- `O9-3` (Ca 7 `slow 3000ms × 1` → Ca 8): `200 OK`, `"elapsedMs":3013`.
- `O9-4` (Ca 9 `fail × 10` → Ca 10): `503 Service Unavailable`, `"detail":"Da thu toi da 4 lan trong 3924 ms. Loi cuoi: HttpRequestException"`.
- `O9-5` (Ca 11): `204 No Content`.

### 2.5. `POST /api/jobs` và Dừng êm / Giết ngay (Bước O10–O11)
- `O10-1` (Ca 18): `201 Created`, `"jobId":4001`, `"taskNo":1`, `"replay":false`.
- `O10-2` (Ca 16 sau ~6s): `"count":1`, task `#1` có `"done":true`.
- `O10-3` (Ca 17, JSON hỏng): `400 Bad Request`.
- `O11-1` (`docker compose stop backendworker`): `[dtc245200040] Worker dang dung (SIGTERM)... xu ly not 0 task, da xu ly 4 task. Tam biet!`
- `O11-2` (`docker compose kill backendworker`): `Exited (137) 1 second ago`.
- `O11-3` (`docker stats --no-stream`): `webapi-1` `37.32MiB`, `backendworker-1` `19.05MiB`.
- `O11-4` (`docker images`): `opsdemo-dtc245200040-webapi:latest` `343MB`, `backendworker:latest` `342MB` (nhỏ hơn ~4 lần so với `mcr.microsoft.com/dotnet/sdk:10.0` `1.3GB`).

## 3. Bảng phá thử PT1–PT4

| Ca | Dự đoán | Kết quả thật & Giải thích | Ảnh |
|---|---|---|---|
| **PT1a** (`lose-reply`, **KHÔNG** `Idempotency-Key`) | Khi Backend xử lý xong nhưng trả `500` (giả lập mất phản hồi), `WebApi` mặc định vẫn retry `POST` nên sẽ gửi lại và có nguy cơ tạo 2 task trùng cho cùng một job. | Đúng như dự đoán. Đây là lỗi **bỏ sót khi gửi (send-omission)**: Backend đã tạo **task #2** (`jobId=4002`) rồi mới trả `HTTP 500`. `WebApi` tưởng lỗi nên tự retry sau `596 ms` → vì không có `Idempotency-Key`, Backend tạo thêm **task #3** cũng cho `jobId=4002`. Kết quả Ca 16 có `count=3` (riêng `jobId=4002` bị **trùng 2 task `#2` và `#3`**). | ![PT1a](anh/PT1a.png) |
| **PT1b** (`lose-reply`, **CÓ** `Idempotency-Key: dtc245200040-bai-01`) | Nhờ gửi kèm `Idempotency-Key`, khi `WebApi` retry, Backend nhận ra khóa đã gặp trước đó nên chỉ trả kết quả cũ, không tạo task mới. | Đúng như dự đoán. Lần gọi đầu Backend tạo **task #4** (`jobId=4003`) rồi trả `HTTP 500`. `WebApi` retry sau `1106 ms` và chuyển tiếp header `Idempotency-Key: dtc245200040-bai-01` → Backend ghi log `(TRUNG KHOA - tra lai ket qua cu)` và trả `200 OK` với `"replay":true`, `taskNo=4`. Kết quả Ca 16 chỉ có **1 task duy nhất (`#4`)** cho `jobId=4003` (đảm bảo **tính lũy đẳng**). | ![PT1b](anh/PT1b.png) |
| **PT2a / PT2b** (dừng/bật `grading-worker`) | *(Sẽ cập nhật sau khi chạy)* | *Chưa chạy do WSL/Docker Desktop trên máy bị treo (`vmmemWSL` / `WslService`).* | — |
| **PT3a / PT3b** (dừng/bật `rabbitmq`) | *(Sẽ cập nhật sau khi chạy)* | *Chưa chạy do WSL/Docker Desktop trên máy bị treo.* | — |
| **PT4** (`RabbitMq__HostName: localhost`) | *(Sẽ cập nhật sau khi chạy)* | *Chưa chạy do WSL/Docker Desktop trên máy bị treo.* | — |

## 4. Commit gợi ý (chưa tự động commit/push)

- `Bai8 - O1: tao solution OpsDemo, MSSV dung chung`
- `Bai8 - O3: WebApi goi Backend (B1)`
- `Bai8 - O4: cau hinh phan lop`
- `Bai8 - O5: health check`
- `Bai8 - O6: Backend day du, cong tac loi`
- `Bai8 - O7: Dockerfile hai giai doan`
- `Bai8 - O8: compose.yaml, chay 2 container (B2)`
- `Bai8 - O9: timeout + retry (B3)`
- `Bai8 - O10: POST /api/jobs, Idempotency-Key, requests.http 18 ca`
- `Bai8 - O11: dung em, quan sat`
- `Bai8 - E1..E4: EduSubmitCompose (net10.0, /health, 4 Dockerfile, compose.yaml)`
