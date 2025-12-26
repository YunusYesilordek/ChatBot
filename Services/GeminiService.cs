using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace ChatBot.Services
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string API_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public GeminiService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
        }

        public async Task<string> SendMessageAsync(string message, List<ChatMessage>? conversationHistory = null)
        {
            try
            {
                var contents = new List<object>();

                // Önceki konuşma geçmişini ekle
                if (conversationHistory != null)
                {
                    foreach (var chatMessage in conversationHistory)
                    {
                        contents.Add(new
                        {
                            role = chatMessage.Role,
                            parts = new[] { new { text = chatMessage.Content } }
                        });
                    }
                }

                // Yeni mesajı ekle
                contents.Add(new
                {
                    role = "user",
                    parts = new[] { new { text = message } }
                });

                var requestBody = new
                {
                    contents = contents,
                    generationConfig = new
                    {
                        temperature = 0.7,
                        topK = 40,
                        topP = 0.95,
                        maxOutputTokens = 2048,
                    },
                    safetySettings = new[]
                    {
                        new { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
                        new { category = "HARM_CATEGORY_HATE_SPEECH", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
                        new { category = "HARM_CATEGORY_SEXUALLY_EXPLICIT", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
                        new { category = "HARM_CATEGORY_DANGEROUS_CONTENT", threshold = "BLOCK_MEDIUM_AND_ABOVE" }
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{API_URL}?key={_apiKey}", content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorObj = JObject.Parse(responseString);
                    var errorMessage = errorObj["error"]?["message"]?.ToString() ?? "Bilinmeyen hata";
                    throw new Exception($"API Hatası: {errorMessage}");
                }

                var responseObject = JObject.Parse(responseString);
                var generatedText = responseObject["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

                if (string.IsNullOrEmpty(generatedText))
                {
                    throw new Exception("API'den boş yanıt alındı.");
                }

                return generatedText;
            }
            catch (TaskCanceledException)
            {
                throw new Exception("İstek zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Bağlantı hatası: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }

    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public ChatMessage(string role, string content)
        {
            Role = role;
            Content = content;
        }
    }
}
