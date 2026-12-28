using JobTracker.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Models;

public class AreasPageViewModel
{
    public int CountryId { get; set; }
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Search { get; set; } = string.Empty;
    public int TotalInCity { get; set; }
    public SelectList? Countries { get; set; }
    public SelectList? Cities { get; set; }
    public List<AreaDto> Areas { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
}