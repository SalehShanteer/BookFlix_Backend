using BookFlix.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookFlix.Infrastructure.Data.Config
{
    public class TerminalConfiguration : IEntityTypeConfiguration<Terminal>
    {
        public void Configure(EntityTypeBuilder<Terminal> builder)
        {
            builder.ToTable("Terminals");
            builder.HasKey(t => t.ID);

            builder.Property(t => t.ClientDeviceId)
                .IsRequired(false)
                .HasMaxLength(100);
            builder.Property(t => t.DeviceName)
                .IsRequired(false)
                .HasMaxLength(100);
            builder.Property(t => t.Browser)
                .IsRequired(false)
                .HasMaxLength(100);
            builder.Property(t => t.IPAddress)
                .IsRequired(false)
                .HasMaxLength(45);
            builder.Property(t => t.LastActiveAt)
                .IsRequired()
                .HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(t => t.CreatedAt)
                .IsRequired();
            builder.Property(t => t.RevokedAt)
                .IsRequired(false);

            builder.HasOne(t => t.User)
                .WithMany(u => u.Terminals)
                .HasForeignKey(t => t.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(t => t.RefreshTokens)
                .WithOne(rt => rt.Terminal)
                .HasForeignKey(rt => rt.TerminalID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
