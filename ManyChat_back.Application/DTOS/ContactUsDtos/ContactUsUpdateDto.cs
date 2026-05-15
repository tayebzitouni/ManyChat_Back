using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.ContactUsDtos
{
    public class ContactUsUpdateDto
    {
        public int Id { get; set; }
        public string Subject { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}
