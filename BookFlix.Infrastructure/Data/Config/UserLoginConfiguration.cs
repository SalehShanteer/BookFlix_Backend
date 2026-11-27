using BookFlix.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookFlix.Infrastructure.Data.Config
{
    public class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
    {
        public void Configure(EntityTypeBuilder<UserLogin> builder)
        {
            builder.ToTable("UserLogins");
            builder.HasKey(ul => ul.ID);

            builder.Property(ul => ul.ProviderID)
                .IsRequired();

            builder.Property(ul => ul.ProviderKey)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(ul => ul.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasIndex(ul => new { ul.ProviderID, ul.ProviderKey })
                .IsUnique();

            builder.HasOne(ul => ul.User)
                .WithMany(u => u.UserLogins)
                .HasForeignKey(ul => ul.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ul => ul.Provider)
                .WithMany(ap => ap.UserLogins)
                .HasForeignKey(ul => ul.ProviderID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
