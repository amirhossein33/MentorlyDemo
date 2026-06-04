namespace CommentService.AI.Interface;

public interface IAiService
{
    Task<string> GenerateCommentSummeryAsync(string[] commentTexts, CancellationToken cancellationToken = default);
}
