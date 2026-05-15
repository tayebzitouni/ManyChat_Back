using ManyChat_back.Core.Entities;
using ManyChat_back.InfraStructre.Configuration;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ManyChat_back.InfraStructre.Data.Contexts
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<FacebookPage> PagesFacebook { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<Broadcast> Broadcasts { get; set; }
        public DbSet<Rate> Rates { get; set; }

        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<KeywordReply> KeywordReplies { get; set; }
        public DbSet<MainClient> MainClients { get; set; }
        public DbSet<ButtonPage> ButtonPages { get; set; }
        public DbSet<Post> Posts { get; set; }
        // setup greeting text
        public DbSet<SetupGreetingText> SetupGreetingTexts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            new ApplicationUserConfiguration().Configure(builder.Entity<ApplicationUser>());
            new RateConfiguration().Configure(builder.Entity<Rate>());
            new ContactUsConfiguration().Configure(builder.Entity<ContactUs>());
            new BroadcastConfiguration().Configure(builder.Entity<Broadcast>());
            new FacebookPageConfiguration().Configure(builder.Entity<FacebookPage>());
            new KeywordReplyConfiguration().Configure(builder.Entity<KeywordReply>());
            new MessageConfiguration().Configure(builder.Entity<Message>());
            new SubscriberConfiguration().Configure(builder.Entity<Subscriber>());
            new PlanConfiguration().Configure(builder.Entity<Plan>());
            new DiscountConfiguration().Configure(builder.Entity<Discount>());

            new MainClientConfiguration().Configure(builder.Entity<MainClient>());
            new ButtonPageConfiguration().Configure(builder.Entity<ButtonPage>());
        }
    }
}
