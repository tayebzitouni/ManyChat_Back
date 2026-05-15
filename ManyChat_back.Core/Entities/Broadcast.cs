using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class Broadcast
    {
        public int Id { get; set; }
        public int PageId { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Status { get; set; } = "Scheduled"; // Scheduled | Published | Failed

        public DateTime? PublishAt { get; set; } // Null → send now

        // Navigation property (recommended)
        public FacebookPage? Page { get; set; }
    }

}
