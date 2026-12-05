using BookFlix.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookFlix.Infrastructure.Data.Config
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");
            builder.HasKey(rt => rt.ID);
            builder.Property(rt => rt.Token)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(rt => rt.ExpiresAt)
                .IsRequired();
            builder.Property(rt => rt.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(rt => rt.RevokedAt)
                .IsRequired(false);

            // Relationships
            builder.HasOne(rt => rt.Terminal)
                .WithMany(t => t.RefreshTokens)
                .HasForeignKey(rt => rt.TerminalID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
