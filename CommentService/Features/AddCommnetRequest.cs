using Carter;
using CommentService.AI.Interface;
using CommentService.Database;
using CommentService.Database.Entities;
using CommentService.Extentions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Mentorly.CommentService.Features;

public static class AddCommentFeature
{
    public record AddCommentRequest(Guid CommenterId, Guid UserId, string Text, float Score);

    public record AddCommentResponse(string CommentId);

    public class AddCommentValidator : AbstractValidator<AddCommentRequest>
    {
        public AddCommentValidator()
        {
            RuleFor(c => c.Text)
                .NotEmpty()
                .NotNull()
                .MaximumLength(1000);

            RuleFor(c => c.Score)
                .Must(c => c is >= 1 and <= 5);
        }
    }


    private static async Task<IResult> Handler(IValidator<AddCommentRequest> validator, CommentDbContext db,
        AddCommentRequest model, IAiService aiServices, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
            return Results.Problem(validationResult.ConvertToProblemDetails());

        var comment = CommentEntity.Create(model.UserId, model.CommenterId, model.Score, model.Text);

        db.Comments.Add(comment);

        await db.SaveChangesAsync(cancellationToken);

        await GenerateCommentSummeryAsync(model, db, aiServices, cancellationToken);

        return Results.Ok(new AddCommentResponse(comment.Id));
    }

    private static async Task GenerateCommentSummeryAsync(AddCommentRequest model, CommentDbContext db,
        IAiService aiServices, CancellationToken cancellationToken)
    {
        var commentSummery = await db.CommentSummaries
            .FirstOrDefaultAsync(c => c.UserId == model.UserId, cancellationToken: cancellationToken);

        if (commentSummery is null)
        {
            commentSummery = CommentSummaryEntity.CreateDefault(model.UserId);
            db.CommentSummaries.Add(commentSummery);
        }

        var comments = await db.Comments.AsNoTracking()
            .Where(c => c.UserId == model.UserId)
            .Select(c => new
            {
                c.Score,
                c.Text
            }).ToArrayAsync(cancellationToken);

        var generatedSummery =
            await aiServices.GenerateCommentSummeryAsync(comments.Select(c => c.Text).ToArray(), cancellationToken);

        commentSummery.Update(generatedSummery, comments.Average(c => c.Score));

        await db.SaveChangesAsync(cancellationToken);
    }

    public class AddCommentEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/AddComment", Handler);
        }
    }
}