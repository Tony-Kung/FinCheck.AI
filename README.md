採用 .NET Minimal API 架構，結合微軟最新 AI 標準化介面，在完全符合金融級資安隱私（100% 本機離線運行）且零 Token 成本的情況下，實現自動化法遵與洗錢風險審查 API。

🛠️ Tech Stack
.net Minimal API
VS Code + REST Client

 🚀 Core Features
Microsoft.Extensions.AI：微軟官方最新制定的 AI 標準化接口，提供極高的系統擴充性，未來可無痛切換至 Azure OpenAI 等雲端服務。
Microsoft.Extensions.AI.Ollama：負責 C#與本機 Ollama 伺服器之間的溝通橋樑。
Ollama (本機 AI 引擎)：本機端的大語言模型（LLM）管理工具，確保敏感金融資料絕不上雲，無隱私外洩疑慮。
Microsoft Phi-3 (大語言模型)：微軟研發的旗艦級小型語言模型（SLM），具備強大的邏輯推理與結構化 JSON 輸出能力。


🏃‍♂️ 如何在本機運行 (How to Run Locally)

 1. 啟動本機 AI 伺服器 (Ollama)
確保你已安裝 [Ollama](https://ollama.com/)，並在電腦的命令提示字元 (CMD) 中執行以下指令下載並啟動模型（請維持視窗開啟）：
```bash
ollama run phi3

1.Run the .NET Web API
開啟vs code終端機輸入
dotnet run

2.Using the VS Code REST Client extension, open test.http and click Send Request
記得修改localhost

3.Example Request Body
json
{
      "name": "大餅",
      "behavior": "今天突然從海外不明帳戶匯入500 萬台幣，且無法說明資金來源。"
}

4.Expected JSON Response
JSON
{
  "isRisk": true,
  "riskLevel": "High",
  "reason": "海外資金來源不明且親俄大於300萬."
}
