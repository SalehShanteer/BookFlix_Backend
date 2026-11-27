using BookFlix.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookFlix.Infrastructure.Data.Config
{
    public class AuthProviderConfiguration : IEntityTypeConfiguration<AuthProvider>
    {
        public void Configure(EntityTypeBuilder<AuthProvider> builder)
        {
            builder.ToTable("AuthProviders");
            builder.HasKey(ap => ap.ID);
            builder.HasIndex(ap => ap.Name)
                .IsUnique();

            builder.Property(ap => ap.ID).ValueGeneratedNever();
            builder.Property(ap => ap.Name)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
