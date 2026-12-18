using System;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebRideSharing.Models
{
    public class Trip
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string PickupLocation { get; set; }
        public string DropoffLocation { get; set; }
        public decimal Fare { get; set; }
        public int Distance { get; set; }
        public int TravelTime { get; set; }
        public DateTime TripTime { get; set; }
        public string  Status { get; set; } 
        public Review? Review { get; set; }
        public int? DriverId { get; set; }
        [ForeignKey ("DriverId")]
        public virtual User? Driver { get; set; }
        public int? RiderId { get; set; }
        [ForeignKey ("RiderId")]
        public virtual User? Rider { get; set; }
        public string? RideOTP { get; set; }
        public bool IsVerified { get; set; } = false;
        public string PaymentMethod { get; set; }
        public bool IsPaid { get; set; } = false;
        
    }  
}