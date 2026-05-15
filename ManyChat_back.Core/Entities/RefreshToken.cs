using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class RefreshToken
    {


        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string Token { get; set; } = null!;
        public DateTime ExpiredOn { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiredOn;
        public DateTime? RevokedOn { get; set; }
        public bool IsActive => RevokedOn == null && !IsExpired;
        public ApplicationUser User { get; set; } = null!;
        public string UserId { get; set; } = null!;

    }
}
