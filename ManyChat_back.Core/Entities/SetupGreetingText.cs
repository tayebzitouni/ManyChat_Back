using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class SetupGreetingText : BaseEntity
    {
        public string Text { get; set; } = null!;
        public string Locale { get; set; } = null!;
        public int PageId { get; set; }
        public FacebookPage Page { get; set; } = null!;
    }
}
