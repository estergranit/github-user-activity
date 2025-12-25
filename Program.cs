using System.Net.Http;
using System.Text.Json;

var username = ValidateAndGetUsername(args);

Console.WriteLine($"Fetching GitHub activity for '{username}'...");

var activityJson = await GetUserActivity(username);

if (activityJson == null)
{
    return;
}

DisplayActivity(activityJson);

static async Task<string?> GetUserActivity(string username)
{
    try
    {
        using var client = new HttpClient();
        // GitHub requires a User-Agent header
        client.DefaultRequestHeaders.Add("User-Agent", "GitHubUserActivity-App");

        var url = $"https://api.github.com/users/{Uri.EscapeDataString(username)}/events";
        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"GitHub API returned {(int)response.StatusCode} {response.ReasonPhrase}.");
            return null;
        }

        var content = await response.Content.ReadAsStringAsync();
        return content;
    }
    catch (Exception ex)
    {
         Console.WriteLine($"Error fetching activity: {ex.Message}");
        return null;
    }
}

static void DisplayActivity(string jsonContent)
{
    try
    {
        using var doc = JsonDocument.Parse(jsonContent);
        var root = doc.RootElement;

        if (root.ValueKind != JsonValueKind.Array)
        {
            Console.WriteLine("Unexpected JSON format: expected an array of events.");
            return;
        }

        foreach (var ev in root.EnumerateArray())
        {
            var type = ev.GetProperty("type").GetString() ?? string.Empty;

            string repoName = string.Empty;
            if (ev.TryGetProperty("repo", out var repo) && repo.TryGetProperty("name", out var nameProp))
            {
                repoName = nameProp.GetString() ?? string.Empty;
            }

            // Extract payload once to avoid repetition
            JsonElement? payload = null;
            if (ev.TryGetProperty("payload", out var payloadElement))
            {
                payload = payloadElement;
            }

            switch (type)
            {
                case "PushEvent":
                    DisplayPushEvent(payload, repoName);
                    break;
                case "IssuesEvent":
                    DisplayIssuesEvent(payload, repoName);
                    break;
                case "WatchEvent":
                    DisplayWatchEvent(repoName);
                    break;
                case "CreateEvent":
                    DisplayCreateEvent(payload, repoName);
                    break;
                case "ForkEvent":
                    DisplayForkEvent(payload, repoName);
                    break;
                default:
                    Console.WriteLine($"{type} on {repoName}");
                    break;
            }
        }
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"Failed to parse activity JSON: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error displaying activity: {ex.Message}");
    }
}

static string GetPayloadString(JsonElement? payload, string key, string defaultValue = "")
{
    if (payload?.TryGetProperty(key, out var prop) == true)
        return prop.GetString() ?? defaultValue;
    return defaultValue;
}

static void DisplayPushEvent(JsonElement? payload, string repoName)
{
    var refValue = GetPayloadString(payload, "ref");
    string branch = refValue.StartsWith("refs/heads/")
        ? refValue.Substring("refs/heads/".Length)
        : "";

    if (!string.IsNullOrEmpty(branch))
        Console.WriteLine($"Pushed to {branch} in {repoName}");
    else
        Console.WriteLine($"Pushed to {repoName}");
}

static void DisplayIssuesEvent(JsonElement? payload, string repoName)
{
    var action = GetPayloadString(payload, "action");

    if (string.Equals(action, "opened", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine($"Opened a new issue in {repoName}");
    }
    else if (!string.IsNullOrEmpty(action))
    {
        Console.WriteLine($"{action} an issue in {repoName}");
    }
    else
    {
        Console.WriteLine($"Issues event in {repoName}");
    }
}

static void DisplayWatchEvent(string repoName)
{
    Console.WriteLine($"Starred {repoName}");
}

static void DisplayCreateEvent(JsonElement? payload, string repoName)
{
    var refType = GetPayloadString(payload, "ref_type");

    if (!string.IsNullOrEmpty(refType))
        Console.WriteLine($"Created {refType} in {repoName}");
    else
        Console.WriteLine($"Created something in {repoName}");
}

static void DisplayForkEvent(JsonElement? payload, string repoName)
{
    string forkee = string.Empty;
    if (payload?.TryGetProperty("forkee", out var fk) == true && fk.TryGetProperty("full_name", out var fn))
    {
        forkee = fn.GetString() ?? string.Empty;
    }

    if (!string.IsNullOrEmpty(forkee))
        Console.WriteLine($"Forked {repoName} to {forkee}");
    else
        Console.WriteLine($"Forked {repoName}");
}

static string ValidateAndGetUsername(string[] args)
{
    if (args.Length == 0)
    {
        Console.WriteLine("Error: No username provided.");
        Console.WriteLine("Usage: github-activity <username>");
        Environment.Exit(1);
    }

    return args[0];
}