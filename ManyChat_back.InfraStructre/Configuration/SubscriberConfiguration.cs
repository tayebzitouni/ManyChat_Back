using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace ManyChat_back.InfraStructre.Configuration
{
    public class SubscriberConfiguration : IEntityTypeConfiguration<Subscriber>
    {
        public void Configure(EntityTypeBuilder<Subscriber> builder)
        {
            builder.Property(s => s.FacebookUserId).IsRequired().HasMaxLength(100);

            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);

            builder.Property(s => s.ProfilePicUrl).HasMaxLength(500);

            builder.Property(s => s.SubscribedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(s => s.IsActive).HasDefaultValue(true);
        }
    }
}
