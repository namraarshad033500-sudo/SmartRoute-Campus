namespace SmartRouteCampus.Models
{
    public class BusDriver
    {
        public int Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? PhoneNo { get; set; }
        public int BusId { get; set; }
        public string? AssignedBusNumber { get; set; }
    }
}