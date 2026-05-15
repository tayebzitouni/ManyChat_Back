using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.SharedDtos
{
    public class AdminData
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
    }
}
