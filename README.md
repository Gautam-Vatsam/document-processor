# Document Processor — Azure Functions

An Azure Functions v4 / .NET 8 isolated-worker demonstration of serverless AI-assisted document workflows.

> This is an independent portfolio sample. It is not employer or client source code. The document Q&A described here is a lightweight demonstration and should not be represented as a complete production RAG platform unless retrieval, chunking, embeddings, and source attribution are implemented and tested.

## What it demonstrates

- Azure Functions v4 with .NET isolated worker.
- HTTP-triggered endpoints for health checks and AI-assisted workflows.
- Azure OpenAI REST API integration.
- Chat completion.
- Document question-answering over supplied document text.
- Ticket categorization and suggestion.
- Application Insights configuration.

## Technology

- C# / .NET 8
- Azure Functions v4 (isolated worker)
- Azure OpenAI REST API
- Application Insights
- Azure Functions Core Tools

## Functions and routes

| Function | Method and route | Purpose |
|---|---|---|
| Health | GET `/api/health` | Health check |
| AI Chat | POST `/api/ai/chat` | Chat completion |
| Document Q&A | POST `/api/ai/document-qa` | Q&A demonstration |
| Ticket Suggestion | POST `/api/ai/suggest-ticket` | Ticket triage suggestion |

Confirm exact route and authorization settings in the function attributes before integrating a client.

## Prerequisites

- .NET 8 SDK
- Azure Functions Core Tools v4
- Azure OpenAI resource and deployment for AI endpoints

## Local setup

Configure `local.settings.json` locally. Do not commit this file with real credentials.

Example:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "AzureOpenAI__Endpoint": "https://YOUR-RESOURCE.openai.azure.com/",
    "AzureOpenAI__ApiKey": "YOUR-KEY",
    "AzureOpenAI__Deployment": "YOUR-DEPLOYMENT"
  }
}
```

Restore, build, and run:

```bash
dotnet restore
dotnet build
func start
```

The local Functions host normally listens on http://localhost:7071.

## Security and operational considerations

- Keep API keys in local secrets or a managed secret store.
- Use managed identity where supported in Azure.
- Validate request sizes and uploaded file types.
- Apply authentication and authorization to non-public endpoints.
- Add rate limiting, timeouts, and retry policies for model calls.
- Avoid logging document contents or personal data.
- Configure Application Insights sampling and retention appropriately.

## Roadmap

- Add durable document storage and processing status.
- Implement chunking and embeddings for a full RAG workflow.
- Add a vector store and source citations.
- Add automated tests for prompt handling and failure cases.
- Add CI build and deployment workflows.
- Add request validation and consistent error contracts.

## Maintainer

**Gautam Vatsam**

- Portfolio: https://gautamvatsam.netlify.app/
- GitHub: https://github.com/Gautam-Vatsam
