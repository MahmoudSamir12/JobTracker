using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs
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
        public int? AreaId { get; set; }
        public string? AreaName { get; set; }

        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? GoogleMapsUrl => !string.IsNullOrEmpty(Address)
                ? $"https://www.google.com/maps/search/{Uri.EscapeDataString(Address)}"
                : null;
    }

    public class CreateCompanyDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int CityId { get; set; }
        public int? AreaId { get; set; }
    }

    public class UpdateCompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int CityId { get; set; }
        public int? AreaId { get; set; }
    }
}
