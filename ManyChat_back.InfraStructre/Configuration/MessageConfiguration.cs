using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace ManyChat_back.InfraStructre.Configuration
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.Property(m => m.Content).IsRequired();

            builder.Property(m => m.SentAt).HasDefaultValueSql("GETUTCDATE()");


            builder
                .HasOne(m => m.Page)
                .WithMany(p => p.Messages)
                .HasForeignKey(m => m.PageId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(m => m.Subscriber)
                .WithMany()
                .HasForeignKey(m => m.SubscriberId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
