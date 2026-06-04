using CommentService.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommentService.Database.Configuration;

public class CommentSummaryEntityConfiguration : IEntityTypeConfiguration<CommentSummaryEntity>
{
    public void Configure(EntityTypeBuilder<CommentSummaryEntity> builder)
    {
        builder.Property(c => c.Id).HasMaxLength(30);

        builder.HasKey(c => c.Id);

        builder.HasIndex(c => c.UserId);
    }
}