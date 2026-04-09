using Microsoft.AspNetCore.Mvc;
using MvpAiCodeReviewRefactoringAssistant.API.Models;
using MvpAiCodeReviewRefactoringAssistant.API.Services;

namespace MvpAiCodeReviewRefactoringAssistant.API.Controllers;

[ApiController]
[Route("api/webhook")]
public class WebhookController : ControllerBase
{
    private readonly IGitHubService _gitHubService;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(IGitHubService gitHubService, ILogger<WebhookController> logger)
    {
        _gitHubService = gitHubService;
        _logger = logger;
    }

    [HttpPost("github")]
    public async Task<IActionResult> HandleGitHubWebhook(
        [FromHeader(Name = "X-GitHub-Event")] string? eventType,
        [FromBody] PullRequestEvent payload)
    {
        if (eventType != "pull_request")
        {
            _logger.LogInformation("Ignoring GitHub event: {EventType}", eventType);
            return Ok(new { message = $"Event '{eventType}' ignored." });
        }

        if (payload.Action is not ("opened" or "synchronize"))
        {
            _logger.LogInformation("Ignoring PR action: {Action}", payload.Action);
            return Ok(new { message = $"PR action '{payload.Action}' ignored." });
        }

        var owner = payload.Repository.Owner.Login;
        var repo = payload.Repository.Name;
        var prNumber = payload.Number;

        _logger.LogInformation("Processing PR #{PrNumber} in {Owner}/{Repo}", prNumber, owner, repo);

        var files = await _gitHubService.GetPullRequestFilesAsync(owner, repo, prNumber);

        _logger.LogInformation("Fetched {FileCount} changed files for PR #{PrNumber}", files.Count, prNumber);

        return Ok(new
        {
            pullRequest = new
            {
                number = prNumber,
                title = payload.PullRequest.Title,
                repository = $"{owner}/{repo}"
            },
            changedFiles = files
        });
    }
}
