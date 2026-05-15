using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.DiscountDtos
{
    public class DiscountCreateDto
    {
        public string Name { get; set; } = null!;
        public decimal Percentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int PlanId { get; set; }
    }
}
