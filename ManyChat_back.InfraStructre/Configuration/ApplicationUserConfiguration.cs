using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManyChat_back.InfraStructre.Configuration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FullName).IsRequired().HasMaxLength(100);

            builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(u => u.IsActive).HasDefaultValue(true);
            builder.Property(u => u.TypeUser).HasConversion<string>().IsRequired();

            builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(15);

            builder
                .HasOne(u => u.MainClient)
                .WithOne(m => m.User)
                .HasForeignKey<MainClient>(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
