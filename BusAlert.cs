using System.ComponentModel.DataAnnotations;

namespace SmartRouteCampus.Models
{
    public class BusAlert
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a driver.")]
        public int? DriverId { get; set; }

        public virtual BusDriver? Driver { get; set; }

        public string? Type { get; set; } // Database ke 'Type' column ke liye

        public string? AlertType { get; set; }

        [Required(ErrorMessage = "Alert message is required.")]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}