namespace SmartRouteCampus.Models
{
    public class BusRoute
    {
        public int Id { get; set; }

        public string RouteName { get; set; } = string.Empty;

        public string StartPoint { get; set; } = string.Empty;

        public string EndPoint { get; set; } = string.Empty;

        public string Stops { get; set; } = string.Empty;

        // One route can have multiple buses
        public ICollection<Bus> Buses { get; set; }
            = new List<Bus>();
    }
}