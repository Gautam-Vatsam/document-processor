# Document Processor — AI, PDF and Event-Driven Samples

A public .NET 8 portfolio repository demonstrating Azure Functions, Azure OpenAI integration, fire-inspection PDF generation, and cloud event-driven architecture.

> These are independently authored demonstrations. They are not employer or client source code. Do not use placeholder settings or sample endpoints as production security controls.

## Projects

### 1. Azure Functions document processor

Located in `DocumentProcessor/`.

- Azure Functions v4 with .NET isolated worker.
- Azure OpenAI chat and document Q&A demonstrations.
- AI-assisted ticket suggestion.
- Application Insights integration points.

The document Q&A sample uses supplied document text as context. It is not a complete RAG pipeline: chunking, embeddings, vector retrieval and source citations remain future enhancements.

[Functions project guide](DocumentProcessor/README.md)

### 2. Fire Inspection PDF Generator

Located in `Samples/FireInspectionPdf/`.

- .NET 8 Minimal API and IronPDF.
- HTML-based fire-door inspection report.
- Property details, inspection summary and door-by-door schedule.
- HTML encoding and request-size limits.

[Fire Inspection PDF project guide](Samples/FireInspectionPdf/README.md)

This is independently authored sample code inspired by common fire-inspection reporting needs. It does not include proprietary employer templates or customer data.

### 3. Azure Event-Driven Architecture

Located in `Samples/AzureEventDriven/`.

- Blob Storage for document payloads.
- Azure Service Bus for asynchronous work dispatch.
- Azure Functions for background processing.
- Idempotency, retries, dead-letter handling and status tracking guidance.

[Event-driven architecture guide](Samples/AzureEventDriven/README.md)

This folder currently contains the architecture guide; the end-to-end deployable worker pipeline remains future work.

### 4. Ask Gautam AI — Standalone Chatbot

Located in `Samples/AskGautamAI/`.

- React + TypeScript client direction.
- ASP.NET Core backend.
- Azure OpenAI called server-side only.
- Curated public professional profile and project knowledge.

[Standalone chatbot guide](Samples/AskGautamAI/README.md)

The current working chat UI component is in [saas-dashboard](https://github.com/Gautam-Vatsam/saas-dashboard/blob/main/src/components/AIChat.jsx). The standalone app and dedicated endpoint remain future work.

## Technology

C# / .NET 8, Azure Functions v4, Azure OpenAI, IronPDF, ASP.NET Core, Azure Service Bus, Blob Storage and Application Insights.

## Security

- Keep API keys and the IronPDF license key in local secrets or a managed secret store.
- Never commit real credentials, customer data, inspection photos or private company templates.
- Add authentication, authorization, rate limiting, request validation and telemetry before deployment.

## Maintainer

**Gautam Vatsam**

- Portfolio: https://gautamvatsam.netlify.app/
- GitHub: https://github.com/Gautam-Vatsam
