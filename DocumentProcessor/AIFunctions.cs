using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace DocumentProcessor;

/// <summary>
/// Azure Functions v4 AI endpoints.
///
/// Demonstrates the generative AI / LLM workflows from the resume:
/// Azure OpenAI chat, document extraction (RAG-lite), and ticket triage.
/// Runs serverless on Azure Functions v4 (.NET isolated worker).
/// </summary>
public class AIFunctions
{
    private readonly ILogger<AIFunctions> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AIFunctions(ILogger<AIFunctions> logger)
    {
        _logger = logger;
    }

    private static string GetEnv(string name, string fallback = "") =>
        Environment.GetEnvironmentVariable(name) ?? fallback;

    /// <summary>
    /// POST /api/ai/chat
    /// AI chat completion via Azure OpenAI REST API.
    /// </summary>
    [Function("AiChat")]
    public async Task<HttpResponseData> Chat(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "ai/chat")] HttpRequestData req)
    {
        using var http = new HttpClient();

        var endpoint = GetEnv("AzureOpenAI__Endpoint", "https://<your-resource>.openai.azure.com");
        var apiKey = GetEnv("AzureOpenAI__ApiKey", "<your-api-key>");
        var deployment = GetEnv("AzureOpenAI__Deployment", "gpt-4o-mini");
        var apiVersion = "2024-02-15-preview";

        var body = await new StreamReader(req.Body).ReadToEndAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            var bad = req.CreateResponse(HttpStatusCode.BadRequest);
            await bad.WriteStringAsync("Missing request body.");
            return bad;
        }

        try
        {
            var chatPayload = new
            {
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful assistant for a property management SaaS." },
                    new { role = "user", content = body }
                },
                temperature = 0.7,
                max_tokens = 500
            };

            var url = $"{endpoint}/openai/deployments/{deployment}/chat/completions?api-version={apiVersion}";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("api-key", apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(chatPayload), Encoding.UTF8, "application/json");

            var response = await http.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            var funcResponse = req.CreateResponse(response.StatusCode);
            funcResponse.Headers.Add("Content-Type", "application/json");
            await funcResponse.WriteStringAsync(responseBody);
            return funcResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI chat function failed");
            var error = req.CreateResponse(HttpStatusCode.InternalServerError);
            await error.WriteStringAsync("AI service unavailable.");
            return error;
        }
    }

    /// <summary>
    /// POST /api/ai/document-qa
    /// RAG-lite: answers questions from provided document text using Azure OpenAI.
    /// </summary>
    [Function("AiDocumentQA")]
    public async Task<HttpResponseData> DocumentQA(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "ai/document-qa")] HttpRequestData req)
    {
        using var http = new HttpClient();

        var endpoint = GetEnv("AzureOpenAI__Endpoint", "https://<your-resource>.openai.azure.com");
        var apiKey = GetEnv("AzureOpenAI__ApiKey", "<your-api-key>");
        var deployment = GetEnv("AzureOpenAI__Deployment", "gpt-4o-mini");
        var apiVersion = "2024-02-15-preview";

        var body = await new StreamReader(req.Body).ReadToEndAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            var bad = req.CreateResponse(HttpStatusCode.BadRequest);
            await bad.WriteStringAsync("Missing document text and question.");
            return bad;
        }

        try
        {
            var input = JsonSerializer.Deserialize<DocumentQARequest>(body, JsonOptions);
            if (input == null || string.IsNullOrWhiteSpace(input.DocumentText) || string.IsNullOrWhiteSpace(input.Question))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("DocumentText and Question are required.");
                return bad;
            }

            var chatPayload = new
            {
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "Answer the question using ONLY the provided document text. If the answer is not in the document, say so."
                    },
                    new
                    {
                        role = "user",
                        content = $"Document: {input.DocumentText}\n\nQuestion: {input.Question}"
                    }
                },
                temperature = 0.3,
                max_tokens = 400
            };

            var url = $"{endpoint}/openai/deployments/{deployment}/chat/completions?api-version={apiVersion}";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("api-key", apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(chatPayload), Encoding.UTF8, "application/json");

            var response = await http.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            // Extract just the assistant's reply for a cleaner client payload
            string answer;
            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                answer = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "No answer.";
            }
            catch
            {
                answer = responseBody;
            }

            var funcResponse = req.CreateResponse(HttpStatusCode.OK);
            funcResponse.Headers.Add("Content-Type", "application/json");
            await funcResponse.WriteStringAsync(JsonSerializer.Serialize(new { answer }, JsonOptions));
            return funcResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI document QA function failed");
            var error = req.CreateResponse(HttpStatusCode.InternalServerError);
            await error.WriteStringAsync("AI service unavailable.");
            return error;
        }
    }

    /// <summary>
    /// POST /api/ai/suggest-ticket
    /// AI ticket triage: category, priority, troubleshooting steps.
    /// </summary>
    [Function("AiSuggestTicket")]
    public async Task<HttpResponseData> SuggestTicket(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "ai/suggest-ticket")] HttpRequestData req)
    {
        using var http = new HttpClient();

        var endpoint = GetEnv("AzureOpenAI__Endpoint", "https://<your-resource>.openai.azure.com");
        var apiKey = GetEnv("AzureOpenAI__ApiKey", "<your-api-key>");
        var deployment = GetEnv("AzureOpenAI__Deployment", "gpt-4o-mini");
        var apiVersion = "2024-02-15-preview";

        var body = await new StreamReader(req.Body).ReadToEndAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            var bad = req.CreateResponse(HttpStatusCode.BadRequest);
            await bad.WriteStringAsync("Missing ticket description.");
            return bad;
        }

        try
        {
            var chatPayload = new
            {
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "You are a property management ticket triage assistant. Given a description, return STRICT JSON only: Category, Priority (Low/Medium/High/Urgent), TroubleshootingSteps (array), Reasoning. No markdown fences."
                    },
                    new { role = "user", content = body }
                },
                temperature = 0.3,
                max_tokens = 400
            };

            var url = $"{endpoint}/openai/deployments/{deployment}/chat/completions?api-version={apiVersion}";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("api-key", apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(chatPayload), Encoding.UTF8, "application/json");

            var response = await http.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            var funcResponse = req.CreateResponse(response.StatusCode);
            funcResponse.Headers.Add("Content-Type", "application/json");
            await funcResponse.WriteStringAsync(responseBody);
            return funcResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI ticket suggestion function failed");
            var error = req.CreateResponse(HttpStatusCode.InternalServerError);
            await error.WriteStringAsync("AI service unavailable.");
            return error;
        }
    }
}

public record DocumentQARequest(string DocumentText, string Question);
