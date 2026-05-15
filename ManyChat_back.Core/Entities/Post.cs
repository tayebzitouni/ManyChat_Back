using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class Post
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = null!;
        public string Body { get; set; } = null!;
      
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string Status { get; set; } = "draft"; // or "published"

        public string? FacebookPostId { get; set; }
        public DateTime? PublishAt { get; set; }

        public int pagefacebookid { get; set; }
        public FacebookPage facebookPage { get; set; }  

    }
}
