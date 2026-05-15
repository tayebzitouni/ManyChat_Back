using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class SetupGreetingTextDto
    {
        public int Id { get; set; }
    
    
        public string Text { get; set; } = null!;
        public string Locale { get; set; } = null!;
        public string PageId { get; set; } = null!;

    }
}