using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace CommentService.Extentions;

public static class ValidationExtensions
{
    public static ProblemDetails ConvertToProblemDetails(this ValidationResult validationResult)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",

        };

        if (validationResult.Errors.Count != 0)
        {
            problemDetails.Extensions["errors"] = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );
        }

        return problemDetails;
    }
}