using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManyChat_back.InfraStructre.Configuration
{
    public class BroadcastConfiguration : IEntityTypeConfiguration<Broadcast>
    {
        public void Configure(EntityTypeBuilder<Broadcast> builder)
        {
            builder.ToTable("Broadcasts");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Message)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(b => b.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Scheduled");

            builder.Property(b => b.PublishAt)
                .HasColumnType("datetime");

            // ✅ Relationship with FacebookPage
            builder.HasOne(b => b.Page)
                .WithMany(p => p.Broadcasts)
                .HasForeignKey(b => b.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
