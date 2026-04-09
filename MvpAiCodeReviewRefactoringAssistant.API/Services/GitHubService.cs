using System.Net.Http.Headers;
using System.Text.Json;
using MvpAiCodeReviewRefactoringAssistant.API.Models;

namespace MvpAiCodeReviewRefactoringAssistant.API.Services;

public class GitHubService : IGitHubService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GitHubService> _logger;

    public GitHubService(HttpClient httpClient, IConfiguration configuration, ILogger<GitHubService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        var token = configuration["GitHub:Token"];
        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        _httpClient.BaseAddress = new Uri("https://api.github.com/");
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MvpAiCodeReviewAssistant/1.0");
        _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        _httpClient.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
    }

    public async Task<IReadOnlyList<PullRequestFile>> GetPullRequestFilesAsync(string owner, string repo, int pullNumber)
    {
        var url = $"repos/{owner}/{repo}/pulls/{pullNumber}/files";
        _logger.LogInformation("Fetching PR files from GitHub: {Url}", url);

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("GitHub API returned {StatusCode}: {Error}", response.StatusCode, error);
            response.EnsureSuccessStatusCode();
        }

        await using var content = await response.Content.ReadAsStreamAsync();
        var files = await JsonSerializer.DeserializeAsync<List<PullRequestFile>>(content);

        return files ?? [];
    }
}
