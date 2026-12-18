namespace WebRideSharing.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public  UserRole Role { get; set; } 
        public string? PhoneNumber { get; set; }
        public string? VehicleModel{ get; set; }
        public string?  VehicleNumber { get; set; }
    }
}