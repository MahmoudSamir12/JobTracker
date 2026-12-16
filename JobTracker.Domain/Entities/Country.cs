using JobTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    public class Country : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;  // "AE", "EG", "SA"
        public string? FlagEmoji { get; set; }             // "🇦🇪"

        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
