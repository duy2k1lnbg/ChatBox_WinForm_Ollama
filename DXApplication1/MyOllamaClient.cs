using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DXApplication1
{
    // ======= Classes JSON =======
    public class OllamaChoice
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("index")]
        public int Index { get; set; }
    }

    public class OllamaResponseModel
    {
        [JsonPropertyName("choices")]
        public OllamaChoice[] Choices { get; set; }
    }

    // ======= Client gọi Ollama API =======
    public class MyOllamaClient
    {
        private readonly HttpClient _client;

        public MyOllamaClient()
        {
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Accept.Clear();
            _client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<string> CallOllamaAPI(string prompt)
        {
            try
            {
                string apiUrl = "http://localhost:11434/v1/completions"; // endpoint đúng cho llama3:8b-instruct-q4_1

                var payload = new
                {
                    model = "llama3:8b-instruct-q4_1",
                    prompt = prompt,
                    temperature = 0.7,
                    max_tokens = 256
                };

                var response = await _client.PostAsJsonAsync(apiUrl, payload);

                // In ra raw JSON để debug
                var rawContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Raw response: " + rawContent);

                response.EnsureSuccessStatusCode();

                var result = JsonSerializer.Deserialize<OllamaResponseModel>(rawContent);

                if (result?.Choices != null && result.Choices.Length > 0)
                    return result.Choices[0].Text;

                return "(Không có phản hồi)";
            }
            catch (Exception ex)
            {
                return "(Lỗi: " + ex.Message + ")";
            }
        }
    }
}