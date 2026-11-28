# document-processor

Azure Functions v4 (.NET 8, isolated worker) demonstrating **event-driven document processing** — the same pattern I used to integrate generative AI / Azure OpenAI + RAG into enterprise document workflows (auto-filling fire-inspection forms, extracting data, generating reports).

## What it demonstrates
- **Azure Functions v4** with HTTP triggers (`Health`, `AiChat`, `AiDocumentQA`, `AiSuggestTicket`)
- **AI chat**: serverless Azure OpenAI chat completion via REST API
- **Document Q&A (RAG-lite)**: answers questions from provided document text using Azure OpenAI
- **AI ticket triage**: category, priority, and troubleshooting steps from free-text
- **Configuration**: App Settings for Azure OpenAI endpoint, API key, deployment name
- **Serverless / event-driven**: designed to run on Azure Functions consumption plan

## Tech stack
- Azure Functions v4 (.NET isolated worker)
- C# / .NET 8
- Azure OpenAI REST API
- Application Insights

## Functions

| Function | Route | Auth | Description |
|----------|-------|------|-------------|
| `Health` | GET /api/health | Anonymous | Health check |
| `AiChat` | POST /api/ai/chat | Function | Azure OpenAI chat completion |
| `AiDocumentQA` | POST /api/ai/document-qa | Function | RAG-lite document question answering |
| `AiSuggestTicket` | POST /api/ai/suggest-ticket | Function | Ticket triage suggestion |

## Run locally
```bash
cd document-processor
dotnet restore
dotnet build
func start
```

Functions available at:
- `GET http://localhost:7071/api/health`
- `POST http://localhost:7071/api/ai/chat`
- `POST http://localhost:7071/api/ai/document-qa`
- `POST http://localhost:7071/api/ai/suggest-ticket`

Set `AzureOpenAI__Endpoint`, `AzureOpenAI__ApiKey`, and `AzureOpenAI__Deployment` in `local.settings.json` before calling AI functions.

## Run locally
```bash
cd document-processor
dotnet restore
dotnet build
func start
```
Functions available at:
- `POST http://localhost:7071/api/documents/process`
- `GET http://localhost:7071/api/health`

## How this maps to my experience
This mirrors the AI-powered document processing I built using Azure Functions, Service Bus, Azure OpenAI, and RAG pipelines to replace manual steps in inspection workflows at Acache Technologies.
