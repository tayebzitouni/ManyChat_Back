using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Core.Entities;
using ManyChat_back.InfraStructre.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.InfraStructre.Data.Repositories
{
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        private readonly ApplicationDbContext _context;

        public PostRepository(ApplicationDbContext context, IConfiguration configuration)
            : base(context, configuration)
        {
            _context = context; // ✅ store it locally
        }

        public async Task<IEnumerable<Post>> GetScheduledPostsAsync(DateTime now)
        {
            return await _context.Posts
                .Include(p => p.facebookPage) // ✅ Include page
                .Where(p => p.Status == "scheduled" && p.PublishAt <= now)
                .ToListAsync();
        }

    }
}
