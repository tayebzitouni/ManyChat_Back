using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.PostsDtos
{
    public class PostUpdateDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string? Link { get; set; }
        public string? PageAccessToken { get; set; }
    }

}
