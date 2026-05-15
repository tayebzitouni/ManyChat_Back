using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class ButtonPage : BaseEntity
    {
        public string Payload { get; set; } = null!;
        public string? Title { get; set; } 



        public int PageId { get; set; }
        public FacebookPage Page { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
