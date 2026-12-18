using Microsoft.AspNetCore.Mvc;
using WebRideSharing.Models;
using WebRideSharing.Interface;
using Microsoft.AspNetCore.Http;

namespace WebRideSharing.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;

        public AccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Email and Password are required!";
                return View();
            }

            var user = _userRepository.GetUser(email, password);
            
            if (user != null)
            {
                HttpContext.Session.Clear();

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Email", user.Email);
                HttpContext.Session.SetString("UserName", user.Name);
         

                if (user.Role == UserRole.Driver) 
                    return RedirectToAction("DriverDashboard", "Trip");
                
                return RedirectToAction("RiderDashboard", "Trip");
            }

            ViewBag.Error = "Invalid Email or Password!";
            return View();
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        } 
    }
}