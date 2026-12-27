using JobTracker.Domain.Common;

namespace JobTracker.Domain.Entities
{
    /// <summary>A district inside a city, e.g. "Silicon Oasis" in Dubai.</summary>
    public class Area : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public int CityId { get; set; }
        public City City { get; set; } = null!;

        public ICollection<Company> Companies { get; set; } = new List<Company>();
    }
}