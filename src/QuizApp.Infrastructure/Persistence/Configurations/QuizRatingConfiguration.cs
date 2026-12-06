using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizApp.Domain.Entities;

namespace QuizApp.Infrastructure.Persistence.Configurations;

public class QuizRatingConfiguration : IEntityTypeConfiguration<QuizRating>
{
    public void Configure(EntityTypeBuilder<QuizRating> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.UserId).IsRequired().HasMaxLength(450);
        builder.Property(r => r.Score).IsRequired();
        builder.HasIndex(r => new { r.QuizId, r.UserId }).IsUnique();
    }
}