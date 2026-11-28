# Azure Event-Driven Processing Sample

This folder documents the event-driven extension path for document and inspection workflows.

## Reference flow

```text
Client upload
  -> API validates metadata and stores file in Blob Storage
  -> API publishes a message to Azure Service Bus
  -> Azure Function consumes the message
  -> Worker processes the document
  -> Result and status are persisted
  -> Notification / callback informs the client
```

## Reliability requirements

- Use a stable message ID and idempotent processing.
- Configure bounded retries and a dead-letter queue.
- Store processing state so clients can poll status.
- Keep large file bytes in Blob Storage; messages should carry a blob reference and metadata.
- Validate tenant authorization before processing and again when reading results.
- Avoid logging document content or personal data.
- Use managed identity and least-privilege access in Azure.

## Suggested stack

.NET 8 isolated Azure Functions, Azure Service Bus, Azure Blob Storage, Azure SQL, Application Insights and Key Vault.

This README is an architecture guide, not a claim that a complete production pipeline is already implemented in this sample.
