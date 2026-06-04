using CommentService.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommentService.Database.Configuration;

public class CommentEntityConfiguration : IEntityTypeConfiguration<CommentEntity>
{
    public void Configure(EntityTypeBuilder<CommentEntity> builder)
    {
        builder.Property(c => c.Id).HasMaxLength(26);

        builder.HasKey(c => c.Id);



        builder.HasIndex(c => c.CommenterId);

        builder.HasIndex(c => c.UserId);


        builder.Property(c => c.Text).HasMaxLength(2000);
        builder.ToTable("comments", "cm");
    }
}
