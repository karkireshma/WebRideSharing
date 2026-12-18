using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.AspNetCore.Http; 
using WebRideSharing.Interface;
using WebRideSharing.Models;

namespace WebRideSharing.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly ITripRepository _tripRepository; 

        public UserController(IUserRepository userRepository, ITripRepository tripRepository)
        {
            _userRepository = userRepository;
            _tripRepository = tripRepository; 
        }
        
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both email and password!";
                return View();
            }

            var user = _userRepository.GetUsers()
                .FirstOrDefault(u => u.Email != null && u.Email.Trim().ToLower() == email.Trim().ToLower()
                                  && u.Password != null && u.Password.Trim() == password.Trim());

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name ?? "");
                HttpContext.Session.SetString("Email", user.Email ?? "");
                HttpContext.Session.SetString("UserRole", user.Role != null ? user.Role.ToString() : "Rider");

                if (user.Role != null && user.Role.ToString() == "Driver")
                {
                    return RedirectToAction("DriverDashboard", "Trip");
                }
                else
                {
                    return RedirectToAction("Rider");
                }
            }

            ViewBag.Error = "Invalid Email or Password!";
            return View();
        }
        
        [HttpGet]
        public IActionResult Rider()
        {
            string name = HttpContext.Session.GetString("UserName");
            string email = HttpContext.Session.GetString("Email");
            int? userId = HttpContext.Session.GetInt32("UserId");
            
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.Name = name;
            ViewBag.Email = email;

            var alltrips = _tripRepository.GetTrips();
            var userTrips = alltrips.Where(t => t.UserId == userId.Value).ToList();
            return View(userTrips); 
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                _userRepository.AddUser(user);
                return RedirectToAction("Login");
            }

            return View(user);
        }
        
        [HttpGet]
        public IActionResult EditProfile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = _userRepository.GetUsers().FirstOrDefault(u => u.Id == userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.Name = user.Name;
            ViewBag.Email = user.Email;
            ViewBag.PhoneNumber = user.PhoneNumber;
            ViewBag.Role = user.Role != null ? user.Role.ToString() : "Rider";
            ViewBag.VehicleModel = user.VehicleModel;
            ViewBag.VehicleNumber = user.VehicleNumber;

            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(string Name, string Email, string PhoneNumber, string VehicleModel, string VehicleNumber)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = _userRepository.GetUsers().FirstOrDefault(u => u.Id == userId.Value);
            if (user != null)
            {
                user.Name = Name;
                user.Email = Email;
                user.PhoneNumber = PhoneNumber;
                user.VehicleModel = VehicleModel;
                user.VehicleNumber = VehicleNumber;

                _userRepository.UpdateUser(user); 

                if (!string.IsNullOrEmpty(Name)) HttpContext.Session.SetString("UserName", Name);
                if (!string.IsNullOrEmpty(Email)) HttpContext.Session.SetString("Email", Email);

                if (user.Role != null && user.Role.ToString() == "Driver")
                {
                    return RedirectToAction("DriverDashboard", "Trip");
                }
            }

            return RedirectToAction("Rider");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateVehicle(string vehicleModel, string vehicleNumber)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = _userRepository.GetUsers().FirstOrDefault(u => u.Id == userId.Value);
            if (user != null)
            {
                user.VehicleModel = vehicleModel;
                user.VehicleNumber = vehicleNumber;

                _userRepository.UpdateUser(user);
            }

            return RedirectToAction("DriverDashboard", "Trip");
        }
    }
}