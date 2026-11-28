using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace DocumentProcessor;

public class ProcessDocumentFunction
{
    private readonly ILogger<ProcessDocumentFunction> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ProcessDocumentFunction(ILogger<ProcessDocumentFunction> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// HTTP-triggered function that receives an uploaded document, kicks off
    /// AI-based extraction (placeholder), and returns a job id.
    ///
    /// Mirrors the AI-powered document processing I built with Azure OpenAI + RAG
    /// to auto-fill inspection forms and replace manual data entry.
    /// </summary>
    [Function("ProcessDocument")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "documents/process")] HttpRequestData req)
    {
        _logger.LogInformation("Document processing request received.");

        var body = await new StreamReader(req.Body).ReadToEndAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            var bad = req.CreateResponse(HttpStatusCode.BadRequest);
            await bad.WriteStringAsync("Missing document payload.");
            return bad;
        }

        var jobId = Guid.NewGuid().ToString();

        _logger.LogInformation("Started document processing job {JobId}", jobId);

        var result = new
        {
            jobId,
            status = "accepted",
            message = "Document queued for AI extraction (Azure OpenAI / RAG pipeline).",
            receivedAt = DateTimeOffset.UtcNow
        };

        var response = req.CreateResponse(HttpStatusCode.Accepted);
        response.Headers.Add("Content-Type", "application/json");
        await response.WriteStringAsync(JsonSerializer.Serialize(result, JsonOptions));
        return response;
    }
}

public class HealthFunction
{
    [Function("Health")]
    public HttpResponseData Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health")] HttpRequestData req,
        FunctionContext context)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "application/json");
        response.WriteStringAsync("{\"status\":\"healthy\"}");
        return response;
    }
}
