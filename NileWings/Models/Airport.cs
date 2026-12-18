namespace NileWings.Models
{
    public class Airport
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string City { get; set; } = default!;
        public string CityAr { get; set; } = default!;
        public string Country { get; set; } = "Egypt";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string TimeZoneId { get; set; } = "Egypt Standard Time";
        public bool IsActive { get; set; } = true;
    }
}
