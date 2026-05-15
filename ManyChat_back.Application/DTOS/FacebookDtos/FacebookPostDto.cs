using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class FacebookPostDto
    {
        public string Id { get; set; } = null!;
        public string Message { get; set; } = null!;
        public DateTime CreatedTime { get; set; }
        public int Mainclient { get; set; }
        public int pageid { get; set; }
    }
}
