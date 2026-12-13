using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartRouteCampus.Models
{
    public class LocationLog
    {
        [Key]
        public int LocationLogId { get; set; }

        public int BusId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public DateTime RecordedAt { get; set; }

        [ForeignKey("BusId")]
        public Bus Bus { get; set; }
    }
}