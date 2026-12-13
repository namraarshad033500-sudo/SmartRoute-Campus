namespace SmartRouteCampus.Models
{
    public class Bus
    {
        public int Id { get; set; }

        public string BusNumber { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        // Existing property - temporarily keep it
        public string Route { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Foreign Key
        public int? RouteId { get; set; }

        // Navigation Property
        public BusRoute? AssignedRoute { get; set; }
    }
}
