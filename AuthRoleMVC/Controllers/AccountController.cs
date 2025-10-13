using AuthRoleMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace AuthRoleMVC.Controllers
{
    public class AccountController : Controller
    {
        // Simulate a user database
        private static List<User> users = new List<User>
        {
            new User { Username = "admin", Password = "admin123", Role = "Admin" },
            new User { Username = "manager", Password = "manager123", Role = "Manager" },
            new User { Username = "user", Password = "user123", Role = "User" }
        };

        // Login Page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Login POST
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                // Store role in TempData for demonstration
                TempData["Role"] = user.Role;
                TempData["Username"] = user.Username;
                return RedirectToAction("Dashboard");
            }
            ViewBag.Message = "Invalid username or password";
            return View();
        }

        public IActionResult Dashboard()
        {
            ViewBag.Username = TempData["Username"];
            ViewBag.Role = TempData["Role"];
            return View();
        }
    }
}
