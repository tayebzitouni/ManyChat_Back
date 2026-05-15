using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManyChat_back.InfraStructre.Configuration
{
    public class FacebookPageConfiguration : IEntityTypeConfiguration<FacebookPage>
    {
        public void Configure(EntityTypeBuilder<FacebookPage> builder)
        {
            builder.Property(p => p.PageId).IsRequired().HasMaxLength(100);

            builder.Property(p => p.PageName).IsRequired().HasMaxLength(200);

            builder.Property(p => p.AccessToken).IsRequired();

            builder.Property(p => p.ConnectedAt).HasDefaultValueSql("GETUTCDATE()");

            builder
                .HasMany(p => p.Subscribers)
                .WithOne(s => s.Page)
                .HasForeignKey(s => s.PageId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(p => p.Messages)
                .WithOne(m => m.Page)
                .HasForeignKey(m => m.PageId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(p => p.Broadcasts)
                .WithOne(b => b.Page)
                .HasForeignKey(b => b.PageId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(p => p.KeywordReplies)
                .WithOne(k => k.Page)
                .HasForeignKey(k => k.PageId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(p => p.SetupGreetingTexts)
                .WithOne(s => s.Page)
                .HasForeignKey(s => s.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
