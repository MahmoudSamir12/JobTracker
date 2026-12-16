using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs.City
{
    public class CreateCityDto
    {
        public string Name { get; set; } = string.Empty;
        public int CountryId { get; set; }
    }
}
