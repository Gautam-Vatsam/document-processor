# Document Processor — AI and PDF Engineering Samples

A public .NET 8 portfolio repository demonstrating Azure Functions, Azure OpenAI integration, and a separate HTML-to-PDF report-generation sample.

> These are independently authored demonstration projects. They are not employer or client source code. Do not use sample tenant identifiers, placeholder settings, or demo endpoints as production security controls.

## Projects

### 1. Azure Functions document processor

Located in `DocumentProcessor/`.

- Azure Functions v4 with .NET isolated worker.
- Azure OpenAI chat and document Q&A demonstrations.
- AI-assisted ticket suggestion.
- Application Insights integration points.

The document Q&A sample uses supplied document text as context. It is not a complete retrieval-augmented generation (RAG) pipeline: chunking, embeddings, vector retrieval and source citations remain future enhancements.

[Read the Functions project guide](DocumentProcessor/README.md)

### 2. Fire Inspection PDF Generator

Located in `Samples/FireInspectionPdf/`.

- .NET 8 minimal API.
- HTML-based fire-door inspection report template.
- IronPDF rendering to downloadable PDF.
- Property details, inspection summary, and multi-page door schedule.
- HTML encoding and request-size limits in the demonstration endpoint.

[Read the Fire Inspection PDF project guide](Samples/FireInspectionPdf/README.md)

The PDF sample is inspired by common fire-inspection reporting requirements. It is independently written and does not include proprietary employer templates, customer information, or production report data.

## Technology

- C# / .NET 8
- Azure Functions v4 (isolated worker)
- Azure OpenAI REST API
- IronPDF
- ASP.NET Core minimal APIs
- Application Insights

## Security and operational notes

- Keep API keys and the IronPDF license key in local secrets or a managed secret store.
- Never commit real credentials, production data, inspection photos, or customer documents.
- Add authentication, authorization, rate limiting, request validation, and telemetry before deploying the samples.
- Review each project's README for prerequisites and local setup.

## Maintainer

**Gautam Vatsam**

- Portfolio: https://gautamvatsam.netlify.app/
- GitHub: https://github.com/Gautam-Vatsam
