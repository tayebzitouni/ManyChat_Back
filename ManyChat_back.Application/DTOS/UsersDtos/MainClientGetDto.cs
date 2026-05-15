using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.UsersDtos
{
    public class MainClientGetDto
    {
        public int Id { get; set; }
        public string? FacebookAccessToken { get; set; }
        public string? FaceBookLongAccessToken { get; set; }
        public string? FacBookUserId { get; set; }
        public string UserId { get; set; } = null!;
    }
}
