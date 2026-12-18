using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; 
using WebRideSharing.Models;
using WebRideSharing.Interface;

namespace WebRideSharing.Controllers
{
    public class TripController : Controller
    {
        private readonly ITripRepository _tripRepository;
        private readonly IUserRepository _userRepository;

        public TripController(ITripRepository tripRepository, IUserRepository userRepository)
        {
            _tripRepository = tripRepository;
            _userRepository = userRepository;
        }

        public IActionResult Index()
        {
            var trips = _tripRepository.GetTrips();
            return View(trips);
        }
        
        public IActionResult DriverDashboard()
        {
            int? driverId = HttpContext.Session.GetInt32("UserId");
            if (driverId == null)
            {
                return RedirectToAction("Login", "User");
            }

            ViewBag.DriverName = HttpContext.Session.GetString("UserName");
            ViewBag.DriverEmail = HttpContext.Session.GetString("Email");
            var currentDriver = _userRepository.GetUsers().FirstOrDefault(u => u.Id == driverId.Value);
            if (currentDriver != null)
            {
                ViewBag.VehicleModel = currentDriver.VehicleModel;
                ViewBag.VehicleNumber = currentDriver.VehicleNumber;
            }

            var allTrips = _tripRepository.GetTrips();
            
            var trips = allTrips
                .Where(t => t.Status == "Pending" || t.DriverId == driverId)
                .OrderByDescending(t => t.Id)
                .ToList();

            ViewBag.TotalRides = trips.Count;
            ViewBag.PendingRides = allTrips.Count(t => t.Status == "Pending");
            ViewBag.ActiveRides = trips.Count(t => t.DriverId == driverId && t.Status == "Accepted");
            ViewBag.CompletedRides = trips.Count(t => t.DriverId == driverId && t.Status == "Completed");
            ViewBag.TotalEarnings = trips
                .Where(t => t.DriverId == driverId && t.Status == "Completed")
                .Sum(t => t.Fare);

            return View("Driver", trips);
        }
        
        public IActionResult RiderDashboard()
        {
            return RedirectToAction("Rider", "User");
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTrip(Trip trip)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            var allTrips = _tripRepository.GetTrips();
            int activeTripCount = allTrips.Count(t => t.UserId == userId.Value && (t.Status == "Pending" || t.Status == "Accepted"));

            if (activeTripCount >= 2)
            {
                TempData["ErrorMessage"] = "You can only have up to 2 active rides at a time. Please complete or cancel existing rides first!";
                return RedirectToAction("Rider", "User");
            }
        
            trip.UserId = userId.Value;
            trip.TripTime = DateTime.Now;
            trip.Status = "Pending";
            trip.IsVerified = false;
            Random rand = new Random();
            trip.RideOTP = rand.Next(1000, 9999).ToString();
            trip.IsVerified = false;

            var (distance, time) = GetTripDetails(trip.PickupLocation, trip.DropoffLocation);
            trip.Distance = distance;
            trip.TravelTime = time;

            if (trip.Distance == 0)
            {
                trip.Fare = 0.00m;
            }
            else
            {
                decimal baseFare = 30.00m;
                decimal perKmRate = 20.00m;
                trip.Fare = baseFare + (trip.Distance * perKmRate);
            }

            if (string.IsNullOrEmpty(trip.PaymentMethod))
            {
                trip.PaymentMethod = "Cash";
            }
        
            _tripRepository.AddTrip(trip);
            TempData["SuccessMessage"] = $"Trip booked successfully! Your Ride OTP is: {trip.RideOTP}";
        
            return RedirectToAction("Rider", "User");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AcceptTrip(int tripId, int id)
        {
            int? driverId = HttpContext.Session.GetInt32("UserId");
            if (driverId == null)
            {
                return RedirectToAction("Login", "User");
            }

            var allTrips = _tripRepository.GetTrips();
            bool hasActiveRide = allTrips.Any(t => t.DriverId == driverId.Value && t.Status == "Accepted");

            if (hasActiveRide)
            {
                TempData["ErrorMessage"] = "You already have an active ongoing ride! Please complete it first.";
                return RedirectToAction("DriverDashboard");
            }

            int targetTripId = tripId > 0 ? tripId : id;

            if (targetTripId > 0)
            {
                _tripRepository.UpdateStatus(targetTripId, "Accepted", driverId.Value);
                TempData["SuccessMessage"] = "Ride accepted successfully! Please verify OTP from rider.";
            }

            return RedirectToAction("DriverDashboard");
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOTP(int tripId, string otp)
        {
            var trip = await _tripRepository.GetTripByIdAsync(tripId);
            if (trip != null)
            {
                if (!string.IsNullOrWhiteSpace(otp) && trip.RideOTP?.Trim() == otp.Trim())
                {
                    trip.IsVerified = true;
                    await _tripRepository.SaveChangesAsync();
                    TempData["SuccessMessage"] = "OTP verified successfully! Ride started.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Invalid OTP! Please check and enter again.";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Trip not found.";
            }
            return RedirectToAction("DriverDashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CompleteTrip(int tripId, int id)
        {
            int? driverId = HttpContext.Session.GetInt32("UserId");
            int targetTripId = tripId > 0 ? tripId : id;

            if (targetTripId > 0 && driverId.HasValue)
            {
                _tripRepository.UpdateStatus(targetTripId, "Completed", driverId.Value);
            }
            
            return RedirectToAction("DriverDashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelTrip(int tripId, int id)
        {
            int targetTripId = tripId > 0 ? tripId : id;

            if (targetTripId > 0)
            {
                _tripRepository.CancelTrip(targetTripId);
            }
            return RedirectToAction("Rider", "User");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteTrip(int tripId, int id)
        {
            int targetTripId = tripId > 0 ? tripId : id;

            if (targetTripId > 0)
            {
                _tripRepository.DeleteTrip(targetTripId);
            }
            return RedirectToAction("Rider", "User");
        }
        
        private (int distance, int time) GetTripDetails(string pickup, string dropoff)
        {
            if (string.IsNullOrEmpty(pickup) || string.IsNullOrEmpty(dropoff))
                return (5, 10);

            string p = pickup.Trim().ToLower();
            string d = dropoff.Trim().ToLower();

            if (p == d) return (0, 0);

            var distances = new Dictionary<string, int>
            {
                { "damak_birtamode", 30 },
                { "damak_kakarvitta", 45 },
                { "damak_itahari", 43 },
                { "damak_dharan", 58 },
                { "damak_biratnagar", 62 },

                { "birtamode_kakarvitta", 15 },
                { "birtamode_itahari", 73 },
                { "birtamode_dharan", 88 },
                { "birtamode_biratnagar", 93 },

                { "itahari_dharan", 15 },
                { "itahari_biratnagar", 21 },
                { "itahari_kakarvitta", 88 },

                { "dharan_biratnagar", 39 },
                { "dharan_kakarvitta", 89 },

                { "kakarvitta_biratnagar", 98 }
            };

            int distance = 10;
            string key1 = $"{p}_{d}";
            string key2 = $"{d}_{p}";

            if (distances.ContainsKey(key1))
            {
                distance = distances[key1];
            }
            else if (distances.ContainsKey(key2))
            {
                distance = distances[key2];
            }
            else
            {
                int estimated = (p.Length + d.Length) * 2;
                distance = estimated < 5 ? 5 : estimated;
            }
            int time = distance * 2;

            return (distance, time);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitReview(int tripId, int rating, string comment)
        {
            var trip = await _tripRepository.GetTripByIdAsync(tripId);

            if (trip != null && trip.Status == "Completed")
            {
                var existingReview = await _tripRepository.GetReviewByTripIdAsync(tripId);

                if (existingReview == null)
                {
                    var review = new Review
                    {
                        TripId = tripId,
                        Rating = rating,
                        Comment = comment ?? "",
                        CreatedAt = DateTime.Now
                    };

                    await _tripRepository.AddReviewAsync(review);
                    await _tripRepository.SaveChangesAsync();
                }
            }
            return RedirectToAction("Rider", "User");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePaymentMethod(int tripId, string paymentMethod)
        {
            var trip = await _tripRepository.GetTripByIdAsync(tripId);
            if (trip != null)
            {
                trip.PaymentMethod = paymentMethod;
                trip.IsPaid = true;
                await _tripRepository.SaveChangesAsync();
                TempData["SucessMessage"] = "Payment Method updated successfully";
            }
            return RedirectToAction("Rider", "User");
        }
    }
}