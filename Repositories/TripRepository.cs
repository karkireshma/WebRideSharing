using WebRideSharing.Data;
using WebRideSharing.Models;
using WebRideSharing.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebRideSharing.Repositories
{
    public class TripRepository : ITripRepository
    {
        private readonly AppDbContext _context;

        public TripRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddTrip(Trip trip)
        {
            if (trip.RiderId == 0 || trip.RiderId == null)
            {
                trip.RiderId = trip.UserId;
            }

            _context.Trips.Add(trip);
            _context.SaveChanges();
        }
        
        public List<Trip> GetTrips()
        {
            return _context.Trips
                .Include(t => t.Review)
                .Include(t => t.Driver)
                .Include(t => t.Rider)
                .OrderByDescending(t => t.Id)
                .ToList();
        }

        public void UpdateStatus(int id, string status, int? driverId = null)
        {
            var trip = _context.Trips.Find(id);
            if (trip != null)
            {
                trip.Status = status;
                
                if (driverId.HasValue)
                {
                    trip.DriverId = driverId.Value;
                }

                _context.SaveChanges();
            }
        }

        public void DeleteTrip(int tripId)
        {
            var trip = _context.Trips.Find(tripId);
            if (trip != null)
            {
                _context.Trips.Remove(trip);
                _context.SaveChanges();
            }
        }

        public async Task<Trip?> GetTripByIdAsync(int id)
        {
            return await _context.Trips
                .Include(t => t.Review)
                .Include(t => t.Rider) 
                .Include(t => t.Driver)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Review?> GetReviewByTripIdAsync(int tripId)
        {
            return await _context.Reviews
                .FirstOrDefaultAsync(r => r.TripId == tripId);
        }

        public async Task AddReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void CancelTrip(int tripId)
        {
            var trip = _context.Trips.Find(tripId);
            if (trip != null)
            {
                if (string.Equals(trip.Status, "Pending", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(trip.Status, "Accepted", StringComparison.OrdinalIgnoreCase))
                {
                    trip.Status = "Cancelled";
                    _context.SaveChanges();
                }
            }
        }
    }
}