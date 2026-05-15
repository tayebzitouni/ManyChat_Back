using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.UsersDtos
{
    public class UserDto
    {
        public string Id { get; set; }
        public  MainClientGetDto ? MainClientGetDto { get; set; }
    }
}
