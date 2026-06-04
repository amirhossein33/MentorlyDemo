using CommentService.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommentService.Database
{
    public class CommentDbContext(DbContextOptions<CommentDbContext> options) : DbContext(options)
    {
        public DbSet<CommentEntity> Comments => base.Set<CommentEntity>();
        public DbSet<CommentSummaryEntity> CommentSummaries => base.Set<CommentSummaryEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CommentDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
