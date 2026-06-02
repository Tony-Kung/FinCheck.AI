using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. 初始化 AI 客戶端（指向本機運行的 Ollama Phi-3）
IChatClient client = new OllamaChatClient(new Uri("http://localhost:11434"), "phi3");

// 2. 建立 POST API
app.MapPost("/check-risk", async (RiskRequest request) =>
{
    string systemPrompt = """
    你是一位嚴格的銀行法遵人員。請根據以下洗錢防制規則，審查使用者的交易行為。
    規則：
    1. 海外資金來源不明且金額龐大（大於300萬）視為高風險。
    2. 短期內頻繁轉帳且金額接近申報門檻視為中風險。

    請一律以繁體中文回答，並嚴格遵循以下 JSON 格式回傳，不要附加任何額外的說明文字或是自創的結束文字 (如 end.)：
    {
      "isRisk": true/false,
      "riskLevel": "High/Medium/Low",
      "reason": "原因說明"
    }
    """;

    var response = await client.GetResponseAsync(new[]    {
        new ChatMessage(ChatRole.System, systemPrompt),
        new ChatMessage(ChatRole.User, $"客戶名稱：{request.Name}，交易行為：{request.Behavior}")
    }, new ChatOptions { ResponseFormat = ChatResponseFormat.Json }); // 強制讓 AI 輸出 JSON

return Results.Content(response.Text, "application/json");
});

app.Run();

// 定義前端傳進來的資料結構
public record RiskRequest(string Name, string Behavior);