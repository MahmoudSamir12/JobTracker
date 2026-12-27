namespace JobTracker.Application.DTOs
{
    public class AreaDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
    }

    public class CreateAreaDto
    {
        public string Name { get; set; } = string.Empty;
        public int CityId { get; set; }
    }
}