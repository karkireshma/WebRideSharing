using System;
using System.ComponentModel.DataAnnotations;

namespace WebRideSharing.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int TripId { get; set; }
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public Trip Trip { get; set; } 

    }
}