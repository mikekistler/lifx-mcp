using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol.Server;

internal class LifxTools
{
    private readonly HttpClient _http;
    private readonly string _token;

    public LifxTools()
    {
        _token = Environment.GetEnvironmentVariable("LIFX_TOKEN") ?? string.Empty;
        _http = new HttpClient();
        if (!string.IsNullOrEmpty(_token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        }
        _http.BaseAddress = new Uri("https://api.lifx.com/v1/");
    }

    [McpServerTool]
    public object ListLights(string selector = "all")
    {
        var resp = _http.GetAsync($"lights/{selector}").GetAwaiter().GetResult();
        var body = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (!resp.IsSuccessStatusCode)
        {
            return new { status = (int)resp.StatusCode, error = body };
        }
        var json = JsonDocument.Parse(body);
        return json.RootElement;
    }

    [McpServerTool]
    public object GetLight(string selector)
    {
        return ListLights(selector);
    }

    public class PowerRequest
    {
        [JsonPropertyName("power")]
        public string Power { get; set; } = "on";
    }

    [McpServerTool]
    public object SetPower(string selector, PowerRequest request)
    {
        var content = new StringContent(JsonSerializer.Serialize(new { power = request.Power }));
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        var resp = _http.PutAsync($"lights/{selector}/state", content).GetAwaiter().GetResult();
        var body = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (!resp.IsSuccessStatusCode)
        {
            return new { status = (int)resp.StatusCode, error = body };
        }
        var json = JsonDocument.Parse(body);
        return json.RootElement;
    }

    public class StateRequest
    {
        [JsonPropertyName("power")]
        public string? Power { get; set; }

        [JsonPropertyName("color")]
        public string? Color { get; set; }

        [JsonPropertyName("brightness")]
        public double? Brightness { get; set; }

        [JsonPropertyName("duration")]
        public double? Duration { get; set; }

        [JsonPropertyName("fast")]
        public bool? Fast { get; set; }
    }

    [McpServerTool]
    public object SetState(string selector, StateRequest request)
    {
        var payload = new Dictionary<string, object?>();
        if (request.Power is not null) payload["power"] = request.Power;
        if (request.Color is not null) payload["color"] = request.Color;
        if (request.Brightness is not null) payload["brightness"] = request.Brightness;
        if (request.Duration is not null) payload["duration"] = request.Duration;
        if (request.Fast is not null) payload["fast"] = request.Fast;

        var content = new StringContent(JsonSerializer.Serialize(payload));
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        var resp = _http.PutAsync($"lights/{selector}/state", content).GetAwaiter().GetResult();
        var body = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (!resp.IsSuccessStatusCode)
        {
            return new { status = (int)resp.StatusCode, error = body };
        }
        var json = JsonDocument.Parse(body);
        return json.RootElement;
    }
}
