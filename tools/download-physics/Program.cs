using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

// Get API key from args or environment
var apiKey = args.Length > 0 ? args[0]
    : Environment.GetEnvironmentVariable("EXA_API_KEY");

if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Usage: download-physics <exa-api-key>");
    Console.WriteLine("  Or set environment variable: EXA_API_KEY");
    return 1;
}

var docsDir = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "PhysicsBot", "documents");
Directory.CreateDirectory(docsDir);

var queries = new[]
{
    "classical mechanics Newton's laws of motion derivation textbook explanation",
    "Lagrangian mechanics Euler-Lagrange equation tutorial derivation",
    "rotational dynamics angular momentum moment of inertia physics",
    "conservation laws energy momentum collisions physics problems solved",
    "simple harmonic motion damped oscillations resonance physics",
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
var jsonOpts = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
};

Console.WriteLine($"Output directory: {docsDir}");
Console.WriteLine($"Searching Exa for 5 physics mechanics topics...\n");

int saved = 0;
foreach (var query in queries)
{
    Console.Write($"[{saved + 1}/5] {query[..Math.Min(50, query.Length)]}... ");

    var body = new
    {
        query,
        numResults = 1,
        type = "auto",
        contents = new { text = new { maxCharacters = 6000 } },
    };

    using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.exa.ai/search");
    req.Headers.Add("x-api-key", apiKey);
    req.Content = JsonContent.Create(body, options: jsonOpts);

    try
    {
        var resp = await http.SendAsync(req);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadFromJsonAsync<JsonElement>(jsonOpts);
        if (!json.TryGetProperty("results", out var results)) { Console.WriteLine("no results"); continue; }

        foreach (var r in results.EnumerateArray())
        {
            var title = r.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "Untitled" : "Untitled";
            var url = r.TryGetProperty("url", out var uProp) ? uProp.GetString() ?? "" : "";
            var text = r.TryGetProperty("text", out var xProp) ? xProp.GetString() ?? "" : "";
            var author = r.TryGetProperty("author", out var aProp) ? aProp.GetString() : null;
            var date = r.TryGetProperty("publishedDate", out var dProp) ? dProp.GetString() : null;

            if (string.IsNullOrWhiteSpace(text)) { Console.WriteLine("empty content"); continue; }

            var safeTitle = string.Join("_", title.Split(Path.GetInvalidFileNameChars())).Trim();
            if (safeTitle.Length > 60) safeTitle = safeTitle[..60];
            var fileName = $"physics_mechanics_{saved + 1}_{safeTitle}.txt";
            var filePath = Path.Combine(docsDir, fileName);

            var header = $"# {title}\n\n";
            header += $"**Source:** {url}\n";
            if (author != null) header += $"**Author:** {author}\n";
            if (date != null) header += $"**Published:** {date}\n";
            header += $"\n---\n\n";

            await File.WriteAllTextAsync(filePath, header + text);
            Console.WriteLine($"OK ({text.Length} chars) -> {fileName}");
            saved++;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"HTTP error: {ex.StatusCode}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

Console.WriteLine($"\nDone! Saved {saved} documents to:");
Console.WriteLine($"  {docsDir}");
Console.WriteLine($"\nNext steps:");
Console.WriteLine($"  1. Launch PhysicsBot");
Console.WriteLine($"  2. Go to Documents > Link Folder");
Console.WriteLine($"  3. Select: {docsDir}");
Console.WriteLine($"  4. Documents will be automatically indexed for RAG");

return 0;
