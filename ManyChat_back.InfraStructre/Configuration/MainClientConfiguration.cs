using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace ManyChat_back.InfraStructre.Configuration
{
    public class MainClientConfiguration : IEntityTypeConfiguration<MainClient>
    {
        public void Configure(EntityTypeBuilder<MainClient> builder)
        {
            builder.Property(m => m.FacebookAccessToken).IsRequired().HasMaxLength(100);
            builder.Property(m => m.FacebookAccessTokenExpiredAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(m => m.FaceBookLongAccessToken).IsRequired().HasMaxLength(100);

            builder.HasMany(m => m.FacebookPages)
                .WithOne(p => p.MainClient)
                .HasForeignKey(p => p.MainClientId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}