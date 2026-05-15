using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Core.Entities;
using ManyChat_back.InfraStructre.Data.Contexts;
using ManyChat_back.InfraStructre.Data.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;

namespace ManyChat_back.InfraStructre.Data.UnitofWork
{
    public class UnitofWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        public IBaseRepository<Discount> Discounts { get; set; }
        public IBaseRepository<ApplicationUser> Users { get; set; }
        public IBaseRepository<RefreshToken> RefreshTokens { get; set; }
        public IBaseRepository<FacebookPage> FacebookPages { get; set; }
        public IBaseRepository<Subscriber> Subscribers { get; set; }
        public IBaseRepository<Broadcast> Broadcasts { get; set; }
        public IBaseRepository<Message> Messages { get; set; }
        public IBaseRepository<ContactUs> ContactUs { get; set; }
        public IBaseRepository<KeywordReply> KeywordReplies { get; set; }
        public IPostRepository Posts2 { get; }

        public IBaseRepository<Rate> Rates { get; set; }
       public IBaseRepository<Plan> Plans { get; set; }

        public IBaseRepository<ButtonPage> ButtonPages { get; set; }
       public  IBaseRepository<Post> Posts { get; set; }
        public IBaseRepository<MainClient> MainClients { get; set; }


        

        public UnitofWork(
            ApplicationDbContext context,
            IBaseRepository<ApplicationUser> users,
             IBaseRepository<Post> posts,
            IBaseRepository<RefreshToken> refreshTokens,
            IBaseRepository<FacebookPage> facebookPages,
            IBaseRepository<Subscriber> subscribers
            , IBaseRepository<MainClient> mainclients,
            
            IBaseRepository<Broadcast> broadcasts,
            IBaseRepository<Message> messages,

            IBaseRepository<ContactUs> contactus,
            IBaseRepository<Discount> discounts,
            IBaseRepository<KeywordReply> keywordReplies,
            IBaseRepository<Rate> rates,
            IBaseRepository<Plan> plans,


           
            IBaseRepository<ButtonPage> buttonPages

        )
        {
            _context = context;
            Users = users;
            RefreshTokens = refreshTokens;
            FacebookPages = facebookPages;
            Subscribers = subscribers;
            Broadcasts = broadcasts;
            MainClients = mainclients;
            Messages = messages;
            Discounts = discounts;
            ContactUs = contactus;
            KeywordReplies = keywordReplies;
            Posts2 = new PostRepository(_context, _configuration);
            Rates = rates;
            Plans = plans;

            ButtonPages = buttonPages;
            Posts = posts;
            

        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public bool SaveChanges()
        {
            var result = _context.SaveChanges();

            return result > 0 ? true : false;
        }

        public async Task<bool> SaveChangesAsync()
        {
            var reault = await _context.SaveChangesAsync();

            return reault > 0 ? true : false;
        }
    }
}
