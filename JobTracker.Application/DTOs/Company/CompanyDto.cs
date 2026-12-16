using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs.Company
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? Description { get; set; }
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;

        public string? Address { get; set; }
        public string? GoogleMapsUrl => !string.IsNullOrEmpty(Address)
                ? $"https://www.google.com/maps/search/{Uri.EscapeDataString(Address)}"
                : null;
    }
}
