# VFR Customer Portal AI Chatbot

ASP.NET Core 8 web app — Text-to-SQL chatbot dùng **Ollama** (local LLM) kết nối
**SQL Server** CustomerPortalDB.

---

## Yêu cầu

| Tool | Version |
|---|---|
| .NET SDK | 8.0+ |
| SQL Server | 2019+ (instance: `sql01\dcsql`) |
| Ollama | latest (https://ollama.com) |
| Model Ollama | `llama3.2` hoặc `codellama` |

---

## Cài đặt nhanh

### 1. Cài Ollama & pull model

```bash
# Cài Ollama trên Windows: https://ollama.com/download
ollama pull llama3.2          # model tổng quát, chạy tốt trên 8GB VRAM
# hoặc model nhỏ hơn:
ollama pull llama3.2:1b
# hoặc model chuyên code/SQL:
ollama pull codellama:7b
```

### 2. Cấu hình connection string

Mở `appsettings.json`, kiểm tra:

```json
{
  "ConnectionStrings": {
    "CustomerPortal": "Server=sql01\\dcsql;Database=CustomerPortalDB;User Id=sa;Password=Vf@2025;TrustServerCertificate=True;Encrypt=False;"
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "Model": "llama3.2",
    "TimeoutSeconds": 120
  }
}
```

> **Lưu ý:** Đổi `Database=CustomerPortalDB` thành tên DB thực tế nếu khác.
> Nếu dùng Windows Auth: thay `User Id=sa;Password=...` bằng `Integrated Security=True`

### 3. Chạy ứng dụng

```bash
cd VFR_CPChatbot
dotnet restore
dotnet run
```

Mở browser: `http://localhost:5000`

---

## Kiến trúc

```
User Question
    │
    ▼
[ChatController.Send]
    │
    ▼
[ChatOrchestrator.ProcessAsync]
    │
    ├─► [OllamaService.GenerateSqlAsync]  ← NL Question + DB Schema → T-SQL
    │       └── POST /api/chat (Ollama local LLM)
    │
    ├─► [DatabaseService.ExecuteQueryAsync]  ← Execute SELECT on SQL Server
    │       └── Microsoft.Data.SqlClient (read-only, max 50 rows)
    │
    └─► [OllamaService.FormatAnswerAsync]  ← Raw rows → Natural language answer
            └── POST /api/chat (Ollama)
```

---

## Bảo mật

- Chỉ cho phép `SELECT` / `WITH (CTE)` — các lệnh `DROP`, `DELETE`, `UPDATE`, `INSERT`, `EXEC` đều bị block
- AntiForgeryToken trên mọi POST request
- Kết quả bị giới hạn tối đa **50 rows** để tránh context quá lớn

---

## Đổi model Ollama

Sửa `appsettings.json`:

```json
"Ollama": { "Model": "codellama:7b" }
```

Model gợi ý cho Text-to-SQL:
- `llama3.2` — balanced, tiếng Việt tốt
- `codellama:7b` — SQL tốt hơn
- `mistral:7b` — nhanh, SQL khá
- `llama3.1:8b` — chất lượng cao nhất trong nhóm local

---

## Endpoints

| Route | Method | Mô tả |
|---|---|---|
| `/` | GET | Chat UI |
| `/Chat/Send` | POST | Gửi câu hỏi, nhận câu trả lời (JSON) |
| `/Chat/Status` | GET | Check DB + Ollama connectivity |

---

## Troubleshoot

| Vấn đề | Giải pháp |
|---|---|
| `Không kết nối được Ollama` | Chạy `ollama serve` trên terminal |
| `SQL Server error` | Kiểm tra firewall, instance name, credentials |
| Model trả về SQL sai | Thử `codellama:7b` hoặc `llama3.1:8b` |
| Timeout | Tăng `Ollama:TimeoutSeconds` trong appsettings |
