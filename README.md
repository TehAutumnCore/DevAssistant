# 🧠 DevAssistant – AI-Powered Developer Assistant

A cross-platform developer assistant built with **.NET MAUI** that integrates with **Large Language Models (LLMs)** to help developers generate, explain, and debug code.  
Originally a two-week mini-project, DevAssistant is now being expanded into a full intelligent coding copilot powered by **Azure OpenAI**.

---

## 🚀 Current Capabilities

- ✨ **Modern chat interface** with user and AI message bubbles  
- 🧩 **MVVM architecture** using `CommunityToolkit.MVVM`  
- 💬 Send messages via **button or Enter key**  
- 🧠 **Markdown + syntax-highlighted code rendering** (via Markdig + WebView)  
- 📏 **Auto-sizing WebView bubbles** for dynamic AI responses  
- 🔐 **Secure API key handling** using .NET **User Secrets**  
- 🧹 Automatic text box clearing after sending  
- 🌐 Fully functional with **Azure OpenAI** (GPT-4o-mini deployment)

---

## 🔑 Configuration

Secrets are managed securely through `.NET user-secrets`:

Example `secrets.json`:
```json
{
  "AzureOpenAI": {
    "Endpoint": "https://your-resource-name.cognitiveservices.azure.com/",
    "ApiKey": "YOUR-SECRET-KEY",
    "DeploymentName": "gpt-4o-mini"
  }
}
```

To set up locally:
```bash
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://your-endpoint"
dotnet user-secrets set "AzureOpenAI:ApiKey" "your-api-key"
dotnet user-secrets set "AzureOpenAI:DeploymentName" "gpt-4o-mini"
```

---

## 🧭 Roadmap & Progress

### ✅ Completed
- Chat UI with clean MVVM separation  
- Markdown → HTML rendering via Markdig  
- Dynamic WebView resizing for formatted responses  
- Integrated Azure OpenAI client  
- User Secrets for secure configuration  
- Deployed GPT-4o-mini endpoint tested successfully  

### 🚧 In Progress
- Persisting chat history via **SQLite**  
- Error handling & loading indicators  
- Improved formatting for long responses  

### 🔮 Planned
- Code context awareness (project file analysis)  
- GitHub repo integration (analyze commits / code)  
- Voice interaction (speech-to-text + TTS)  
- Local inference using ONNX Runtime  
- Azure Functions orchestration + Cognitive Search

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-------------|
| **Frontend/UI** | .NET MAUI (.NET 9) |
| **Architecture** | MVVM (`CommunityToolkit.MVVM`) |
| **AI Layer** | Azure OpenAI (GPT-4o-mini) |
| **Rendering** | WebView2 + Markdig Markdown parser |
| **Secrets** | .NET User Secrets |
| **Storage (planned)** | SQLite + EF Core |
| **Cloud (planned)** | Azure Functions, Cognitive Search |

---

## 📂 Project Structure

```
DevAssistant/
│
├── App.xaml / App.xaml.cs
│   └── Global resources and app entry point
│
├── MauiProgram.cs
│   └── Dependency Injection (LlmService, ChatViewModel)
│
├── Models/
│   └── ChatMessage.cs
│       → Defines message structure (content + sender flag)
│
├── ViewModels/
│   └── ChatViewModel.cs
│       → Core logic: handles input, LLM calls, and UI binding
│
├── Views/
│   └── MainPage.xaml(.cs)
│       → Main UI with user/AI chat bubbles and input box
│
├── Services/
│   └── LlmService.cs
│       → Handles Azure OpenAI API calls and response parsing
│
├── Helpers/
│   ├── MarkdownToHtml.cs
│   │   → Converts Markdown to HTML for rendering in WebView
│   └── InverseBoolConverter.cs
│       → Toggles visibility between user and AI bubbles
│
└── Resources/
    ├── Styles/
    │   ├── Colors.xaml
    │   └── Styles.xaml
    └── Images/
        → App icons, visuals, etc.
```

---

## 🧩 Architecture Overview

```text
User Input → ChatViewModel → LlmService → Azure OpenAI
       ↑                                   ↓
MainPage.xaml ← (Binding) ← Message List ← Response
```

This flow maintains a clean separation of concerns while allowing asynchronous calls to Azure OpenAI without freezing the UI.

---

## 🧱 Recent Updates

| Date | Update |
|------|---------|
| **Oct 2025** | Added Azure OpenAI integration (GPT-4o-mini) |
| **Oct 2025** | Added Markdown + syntax highlighting support |
| **Oct 2025** | Improved dynamic resizing of WebView bubbles |
| **Oct 2025** | Refactored to MVVM with CommunityToolkit.MVVM |
| **Oct 2025** | Initial MAUI project setup and chat UI prototype |

---

## 🖼️ Demo (Coming Soon)
- 🪟 Windows Desktop UI (stable)  
- 📱 Android build in progress  
- ✨ Markdown + code rendering preview  

---

## 👤 Author

**Gary Rojas**  
U.S. Air Force Veteran | Software Developer | MSSA Cloud Application Development Fellow  

📫 [LinkedIn](#) • [GitHub](#) • [Portfolio](#)

---

> “Building DevAssistant isn’t just about writing code — it’s about creating an AI-powered developer companion that understands how you code and why.”