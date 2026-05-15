using ManyChat_back.Application.DTOS.DiscountDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.PlanDtos
{
    public class PlanGetDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<DiscountGetDto>? Discounts { get; set; }

        // Optional: computed field for front-end
        public decimal FinalPrice
        {
            get
            {
                var activeDiscount = Discounts?.FirstOrDefault(d => d.IsCurrentlyActive);
                if (activeDiscount == null) return Price;
                return Price - (Price * (activeDiscount.Percentage / 100));
            }
        }
    }
}
