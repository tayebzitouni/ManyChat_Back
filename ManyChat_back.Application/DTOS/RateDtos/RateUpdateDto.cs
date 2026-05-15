using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.RateDtos
{
    public class RateUpdateDto
    {
        public int Id { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Stars { get; set; }
    }
}
