using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManyChat_back.InfraStructre.Configuration
{
    public class ButtonPageConfiguration : IEntityTypeConfiguration<ButtonPage>
    {
        public void Configure(EntityTypeBuilder<ButtonPage> builder)
        {
            builder.HasKey(bp => bp.Id);

            builder.Property(bp => bp.Payload).IsRequired().HasMaxLength(1000);

            builder.Property(bp => bp.Title).HasMaxLength(200);

            builder.Property(bp => bp.PageId).IsRequired();

            builder.Property(bp => bp.IsActive).HasDefaultValue(true);

            // Configure relationship with FacebookPage
            builder
                .HasOne(bp => bp.Page)
                .WithMany()
                .HasForeignKey(bp => bp.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
