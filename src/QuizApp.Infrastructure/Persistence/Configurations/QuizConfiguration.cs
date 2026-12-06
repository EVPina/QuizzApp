using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizApp.Domain.Entities;

namespace QuizApp.Infrastructure.Persistence.Configurations;

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Title).IsRequired().HasMaxLength(150);
        builder.Property(q => q.Description).HasMaxLength(1000);
        builder.Property(q => q.Category).IsRequired().HasMaxLength(50);
        builder.Property(q => q.CreatorId).IsRequired().HasMaxLength(450);
        builder.Property(q => q.AverageRating).HasPrecision(3, 2);
        builder.HasIndex(q => q.Category);
        builder.HasIndex(q => q.AverageRating);

        builder.HasMany(q => q.Questions)
               .WithOne(x => x.Quiz)
               .HasForeignKey(x => x.QuizId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(q => q.Ratings)
               .WithOne(r => r.Quiz)
               .HasForeignKey(r => r.QuizId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}