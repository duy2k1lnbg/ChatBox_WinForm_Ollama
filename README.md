ChatBox – WinForms Chat with Ollama llama3:8b-instruct-q4_1
Overview

DXApplication1 is a Windows Forms application targeting .NET Framework that allows users to interact with the llama3:8b-instruct-q4_1 model running locally on Ollama.

Key features:

Clean and simple chat interface with history display.

AI responses retrieved via Ollama /v1/completions API.

Local execution ensures privacy and fast response times.

Features

Interactive Chat: Supports multiple messages with history display.

User-Friendly UI: TextBox for user input, Send button, and ListBox for chat history.

Local AI Processing: Uses Ollama Desktop for running models locally.

Extensible: Can be enhanced with timestamps, logging, and streaming responses.

Requirements

Operating System: Windows 10 or later.

IDE: Visual Studio 2019/2022 (or compatible).

.NET Framework: 4.7.2 or higher (compatible with WinForms).

Ollama Desktop: Installed, with llama3:8b-instruct-q4_1 pulled.

Setup Ollama
# Start Ollama server
ollama serve

# List available models
ollama list

# Pull the model if needed
ollama pull llama3:8b-instruct-q4_1
Project Structure
DXApplication1/
│
├─ MyOllamaClient.cs      # Handles API requests to Ollama
├─ MainForm.cs            # WinForms logic and event handling
├─ MainForm.Designer.cs   # UI layout (ListBox, TextBox, Button)
└─ Program.cs             # Entry point
API Integration

Endpoint:

POST http://localhost:11434/v1/completions

Request JSON Example:

{
  "model": "llama3:8b-instruct-q4_1",
  "prompt": "Hello",
  "temperature": 0.7,
  "max_tokens": 256
}

Sample Response:

{
  "choices": [
    {
      "text": "Hello! It's nice to meet you..."
    }
  ]
}

Extract the AI response from choices[0].text.

Running the Application

Open the project in Visual Studio targeting .NET Framework 4.7.2+.

Build the solution: Build → Rebuild Solution.

Ensure the Ollama server is running (ollama serve).

Run the application (F5).

Type your message in the input box and click Send.

Chat history will appear in the ListBox with User and AI messages.
Check model availability (ollama list).

Ensure endpoint /v1/completions and request payload are correct.# DXApplication1
