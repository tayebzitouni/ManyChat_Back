using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class Discount
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!; // Example: "Summer Sale"
        public decimal Percentage { get; set; }   // 10 = 10%
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;

        // Foreign key to Plan
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        // Computed property
        public bool IsCurrentlyActive =>
            IsActive && DateTime.UtcNow >= StartDate && DateTime.UtcNow <= EndDate;
    }
}
