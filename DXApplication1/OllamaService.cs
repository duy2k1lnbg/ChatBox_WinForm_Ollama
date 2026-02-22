using Microsoft.Extensions.AI;
using OllamaSharp;
using OllamaSharp.Models.Chat;
using System;
using System.Threading.Tasks;

namespace DXApplication1.Services
{
    public class OllamaService
    {
        private readonly OllamaApiClient client;

        public OllamaService()
        {
            // Kết nối Ollama server local
            client = new OllamaApiClient(new Uri("http://localhost:11434/api/chat"));
            client.SelectedModel = "llama3:8b-instruct-q4_1";
        }

        // Gọi Ollama, trả về text
        public async Task<string> SendPromptAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                return string.Empty;

            try
            {
                var request = new ChatRequest
                {
                    Messages = new[] { new ChatMessage("user", prompt) }
                };

                var response = await client.ChatAsync(request);
                return response.Text;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}