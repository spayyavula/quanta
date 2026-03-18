# Quanta

**AI-powered physics research and learning assistant for Windows.**

Quanta combines multi-LLM chat, document-based RAG, web search, and guided research tools — all designed specifically for physics students and researchers.

![.NET 8](https://img.shields.io/badge/.NET-8.0-blue) ![Windows](https://img.shields.io/badge/platform-Windows-blue) ![License](https://img.shields.io/badge/license-MIT-green)

## Features

### AI Chat with LaTeX
- Chat with **OpenAI**, **Anthropic (Claude)**, **Google Gemini**, or **Ollama** (local)
- Beautiful LaTeX equation rendering via KaTeX
- Markdown support with syntax highlighting
- Stream responses in real-time

### Document Library & RAG
- Upload PDFs, Word docs, text files, and markdown
- **Link local folders** — files referenced in-place, no duplication
- **OneDrive integration** — auto-detects your OneDrive folder
- Automatic text extraction, chunking, and full-text search indexing (SQLite FTS5)
- Every chat message searches your documents — answers are grounded in your materials

### Exa Web Search
- Toggle web search on/off in the chat bar
- Semantic search finds academic content via [Exa](https://exa.ai)
- **Save to Library** — save web results as PDFs, automatically indexed for future RAG

### Research Toolkit
Five guided, step-by-step tools for physics work:

| Tool | Steps | Purpose |
|------|-------|---------|
| **Experiment Designer** | 5 | Variables, methodology, error analysis, complete plan |
| **Report Writer** | 7 | Abstract through Conclusion, academic formatting |
| **Data Analysis** | 3 | Uncertainty propagation, curve fitting, interpretation |
| **Problem Solver** | 2 | Full solution or hint mode for guided learning |
| **Concept Explorer** | 2 | Deep dives into any physics topic |

- Projects auto-save and can be resumed later
- Export to PDF via QuestPDF
- RAG + web search available in research tools

### Welcome Tour
- Interactive animated walkthrough on first launch
- Covers all features with smooth animations
- Accessible anytime via the "? Tour & Help" button

## Getting Started

### Prerequisites
- Windows 10/11 (x64)
- WebView2 Runtime (pre-installed on Windows 11)
- At least one API key: [OpenAI](https://platform.openai.com/api-keys), [Anthropic](https://console.anthropic.com/), [Google Gemini](https://aistudio.google.com/apikey), or [Ollama](https://ollama.com) (free, local)

### Download
Download `Quanta.exe` from the [Releases](../../releases) page. No installation required — just run it.

### Build from Source
```bash
git clone https://github.com/spayyavula/quanta.git
cd quanta
dotnet build
dotnet run --project src/PhysicsBot.App
```

### Create Distributable
```bash
# Self-contained exe (~86 MB, no .NET runtime needed)
dotnet publish src/PhysicsBot.App/PhysicsBot.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o build/publish

# With installer (requires Inno Setup)
build.bat
```

## Quick Start

1. Launch Quanta
2. Go to **Settings** → enter your API key (OpenAI, Anthropic, or Gemini)
3. **Chat** → ask any physics question (LaTeX renders automatically)
4. **Documents** → upload your textbooks/notes for RAG-powered answers
5. **Research** → use guided tools for experiments, reports, and problem solving

## Tech Stack

- **.NET 8** / WPF with [WPF-UI](https://github.com/lepoco/wpfui) (Fluent design)
- **WebView2** for rich content rendering (KaTeX + marked.js)
- **SQLite** with FTS5 for document search
- **QuestPDF** for PDF export
- **CommunityToolkit.Mvvm** for MVVM architecture
- Multi-LLM: OpenAI, Anthropic, Gemini, Ollama providers
- [Exa](https://exa.ai) for semantic web search

## Project Structure

```
src/
├── PhysicsBot.Core/          # Business logic (no UI dependency)
│   ├── Database/             # SQLite service
│   ├── Documents/            # Text extraction, chunking, RAG, OneDrive
│   ├── LLM/                  # Provider implementations
│   ├── Research/             # Tool definitions, research service, PDF export
│   ├── Services/             # Chat service
│   └── WebSearch/            # Exa client, web search service
├── PhysicsBot.App/           # WPF application
│   ├── Converters/           # Value converters
│   ├── ViewModels/           # MVVM ViewModels
│   └── Views/                # XAML views + code-behind
├── tools/                    # Utility scripts
└── installer/                # Inno Setup script
```

## License

[MIT](LICENSE)
