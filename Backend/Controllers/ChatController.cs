using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Backend.Controllers;

// ✅ Request model (important fix)
public class ChatRequest
{
    public string Message { get; set; }
}

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly HttpClient _http = new HttpClient();

    public ChatController(IConfiguration config)
    {
        _config = config;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequest body)
    {
        try
        {
            // ✅ Get user input safely
            string userMessage = body?.Message;

            if (string.IsNullOrEmpty(userMessage))
                return BadRequest("Message is required");

            var apiKey = _config["GeminiApiKey"];

            if (string.IsNullOrEmpty(apiKey))
                return BadRequest("API key missing");

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = userMessage }
                        }
                    }
                }
            };

            // 🔥 Call Gemini API
            var response = await _http.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash-latest:generateContent?key={apiKey}",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            );

            var json = await response.Content.ReadAsStringAsync();

            // 🔍 Debug log
            Console.WriteLine("=== GEMINI RESPONSE ===");
            Console.WriteLine(json);

            var doc = JsonDocument.Parse(json);

            // ❌ Handle API error response
            if (doc.RootElement.TryGetProperty("error", out var error))
            {
                return BadRequest(new
                {
                    error = "Gemini API error",
                    details = error.ToString()
                });
            }

            // ❌ Handle missing candidates
            if (!doc.RootElement.TryGetProperty("candidates", out var candidates))
            {
                return BadRequest(new
                {
                    error = "Invalid Gemini response",
                    raw = json
                });
            }

            // ✅ Safe extraction
            string reply = candidates[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return Ok(new { reply });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = "Internal server error",
                message = ex.Message
            });
        }
    }
}