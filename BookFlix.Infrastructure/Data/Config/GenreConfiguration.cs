using BookFlix.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookFlix.Infrastructure.Data.Config
{
    public class GenreConfiguration : IEntityTypeConfiguration<Genre>
    {
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            builder.ToTable("Genres");
            builder.HasKey(g => g.ID);
            builder.HasIndex(g => g.Name)
                .IsUnique();

            builder.Property(g => g.ID).ValueGeneratedNever();
            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
