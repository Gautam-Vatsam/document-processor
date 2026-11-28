# Ask Gautam AI — Standalone Chatbot

A standalone portfolio chatbot concept for answering questions about Gautam's professional profile, engineering projects and technical expertise.

## Proposed architecture

- React + TypeScript chat client.
- ASP.NET Core 8 backend API.
- Azure OpenAI accessed only from the backend.
- Curated profile/project knowledge base.
- Retrieval with source-aware answers as a future RAG enhancement.
- Rate limiting, input validation, telemetry and abuse protection.

## Privacy and security

- Never put Azure OpenAI keys in frontend code.
- Do not expose private employer code, customer details, production data or confidential architecture.
- Only use public profile information and explicitly approved project descriptions.
- Apply request limits and protect the endpoint from automated abuse.

## Current status

The existing React chatbot UI is in [saas-dashboard](https://github.com/Gautam-Vatsam/saas-dashboard/blob/main/src/components/AIChat.jsx) and calls the existing authenticated API endpoint. This folder records the standalone deployment architecture; a separate deployable React/TypeScript app and dedicated backend endpoint remain to be implemented and tested.
