using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManyChat_back.InfraStructre.Configuration
{
    public class KeywordReplyConfiguration : IEntityTypeConfiguration<KeywordReply>
    {
        public void Configure(EntityTypeBuilder<KeywordReply> builder)
        {
            builder.Property(k => k.Keyword).IsRequired().HasMaxLength(100);

            builder.Property(k => k.ReplyText).IsRequired();

            builder
                .HasOne(k => k.Page)
                .WithMany(p => p.KeywordReplies)
                .HasForeignKey(k => k.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
