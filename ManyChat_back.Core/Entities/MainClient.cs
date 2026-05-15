using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class MainClient : BaseEntity
    {
        [Column(TypeName = "nvarchar(max)")]
        public string? FacebookAccessToken { get; set; }
        public DateTime? FacebookAccessTokenExpiredAt { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? FaceBookLongAccessToken { get; set; }


        public string? FacBookUserId { get; set; }

        // relation with application user
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        // relation with facebook page
        public ICollection<FacebookPage> FacebookPages { get; set; } = new List<FacebookPage>();
    }
}
