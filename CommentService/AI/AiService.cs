using CommentService.AI.Interface;
using Microsoft.SemanticKernel.TextGeneration;
using System.Text;

namespace CommentService.AI;

public class AiService(ITextGenerationService textGenerationService) : IAiService
{
    public async Task<string> GenerateCommentSummeryAsync(string[] commentTexts, CancellationToken cancellationToken = default)
    {
        var stringBuilder = new StringBuilder();

        foreach (var commentText in commentTexts)
        {
            stringBuilder.AppendLine($"- {commentText}");
        }

        var prompt =
            string.Format(Prompts.CommentSummery, stringBuilder);

        var summeryContent = await textGenerationService.GetTextContentsAsync(prompt, cancellationToken: cancellationToken);

        stringBuilder.Clear();

        foreach (var textContent in summeryContent)
        {
            stringBuilder.Append(textContent.Text);
        }

        return stringBuilder.ToString();
    }
}
