using MvpAiCodeReviewRefactoringAssistant.API.Models;

namespace MvpAiCodeReviewRefactoringAssistant.API.Services;

public interface IGitHubService
{
    Task<IReadOnlyList<PullRequestFile>> GetPullRequestFilesAsync(string owner, string repo, int pullNumber);
}
