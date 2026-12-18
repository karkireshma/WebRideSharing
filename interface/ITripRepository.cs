using System.Collections.Generic;
using System.Threading.Tasks;
using WebRideSharing.Models;

namespace WebRideSharing.Interface
{
    public interface ITripRepository
    {
        void AddTrip(Trip trip);
        List<Trip> GetTrips();
        void UpdateStatus(int id, string status, int? driverId = null);
        void DeleteTrip(int tripId);
        void CancelTrip(int tripId); 
        
        Task<Trip?> GetTripByIdAsync(int id);
        Task<Review?> GetReviewByTripIdAsync(int tripId);
        Task AddReviewAsync(Review review);
        Task SaveChangesAsync();
    }
}
