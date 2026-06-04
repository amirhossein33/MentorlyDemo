using CommentService.Database;
using Microsoft.EntityFrameworkCore;

namespace CommentService.Extentions;

public static class WebApplicationBuilderExtensions
{
    public static async Task ApplyDbMigrationsAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var db = scope.ServiceProvider.GetRequiredService<CommentDbContext>();

        await db.Database.MigrateAsync();
    }
}
