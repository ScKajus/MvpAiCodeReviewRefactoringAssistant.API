using System.Text.Json.Serialization;

namespace MvpAiCodeReviewRefactoringAssistant.API.Models;

public class PullRequestEvent
{
    [JsonPropertyName("action")]
    public string Action { get; set; } = string.Empty;

    [JsonPropertyName("number")]
    public int Number { get; set; }

    [JsonPropertyName("pull_request")]
    public PullRequest PullRequest { get; set; } = new();

    [JsonPropertyName("repository")]
    public Repository Repository { get; set; } = new();
}

public class PullRequest
{
    [JsonPropertyName("number")]
    public int Number { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public string State { get; set; } = string.Empty;

    [JsonPropertyName("html_url")]
    public string HtmlUrl { get; set; } = string.Empty;
}

public class Repository
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("full_name")]
    public string FullName { get; set; } = string.Empty;

    [JsonPropertyName("owner")]
    public RepositoryOwner Owner { get; set; } = new();
}

public class RepositoryOwner
{
    [JsonPropertyName("login")]
    public string Login { get; set; } = string.Empty;
}
