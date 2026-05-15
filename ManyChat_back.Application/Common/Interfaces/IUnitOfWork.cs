using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<ApplicationUser> Users { get; set; }
        IBaseRepository<ContactUs> ContactUs { get; set; }
        IBaseRepository<RefreshToken> RefreshTokens { get; set; }
        IBaseRepository<FacebookPage> FacebookPages { get; set; }
        IBaseRepository<Subscriber> Subscribers { get; set; }
        IBaseRepository<Broadcast> Broadcasts { get; set; }
        IBaseRepository<Message> Messages { get; set; }
        IBaseRepository<KeywordReply> KeywordReplies { get; set; }

        IBaseRepository<Discount> Discounts { get; set; }
        IBaseRepository<Rate> Rates { get; set; }
        IBaseRepository<Plan> Plans { get; set; }


        public IBaseRepository<MainClient> MainClients { get; set; }
        IBaseRepository<ButtonPage> ButtonPages { get; set; }

          IBaseRepository<Post> Posts { get; set; }
        public IPostRepository Posts2 { get; }
        // IBaseRepository<PersistentMenuPage> PersistentMenuPages { get; set; }



        Task<bool> SaveChangesAsync();

        bool SaveChanges();

        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
