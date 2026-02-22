using System;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DXApplication1
{
    public partial class MainForm : Form
    {
        private readonly HttpClient _client;

        public MainForm()
        {
            InitializeComponent();
            _client = new HttpClient();
        }

        // ===== JSON classes =====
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

        // ===== Call Ollama API =====
        private async Task<string> CallOllamaAPI(string prompt)
        {
            try
            {
                string apiUrl = "http://localhost:11434/v1/completions";

                var payload = new
                {
                    model = "llama3:8b-instruct-q4_1",
                    prompt = prompt,
                    temperature = 0.7,
                    max_tokens = 256
                };

                var response = await _client.PostAsJsonAsync(apiUrl, payload);

                // Debug raw JSON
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

        // ===== Button Send click =====
        private async void btnSend_Click(object sender, EventArgs e)
        {
            string userInput = tbMessage.Text.Trim();
            if (string.IsNullOrEmpty(userInput))
                return;

            // Add user message to chat
            lbChat.Items.Add("You: " + userInput);
            tbMessage.Clear();

            // Call API
            lbChat.Items.Add("AI: Đang chờ phản hồi...");
            int lastIndex = lbChat.Items.Count - 1;

            string response = await CallOllamaAPI(userInput);

            // Replace temporary "Đang chờ phản hồi..." với kết quả
            lbChat.Items[lastIndex] = "AI: " + response;

            // Scroll to bottom
            lbChat.TopIndex = lbChat.Items.Count - 1;
        }
    }
}