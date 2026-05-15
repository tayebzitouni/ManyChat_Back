using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.PostsDtos
{
    public class PostCreateDto
    {
        public string Title { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string? Link { get; set; }  // optional external link
        public string? PageAccessToken { get; set; }  // required for Facebook
        public DateTime? PublishAt { get; set; }
        public int FacebookPageId { get; set; }


    }
}
