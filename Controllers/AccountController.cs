using Microsoft.AspNetCore.Mvc;
using TravelAgencySystem.Data;
using TravelAgencySystem.Models;
using TravelAgencySystem.Helpers;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace TravelAgencySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // REGISTER (GET)
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER (POST)
        [HttpPost]
        public IActionResult Register(Customer c)
        {
            if (ModelState.IsValid)
            {
                _context.Customers.Add(c);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }

            return View(c);
        }

        // LOGIN (GET)
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN (POST)
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            /*  var user = _context.Users
                  .FirstOrDefault(u => u.Email == email && u.Password == password);*/
            var user = _context.Customers
                  .FirstOrDefault(x => x.Email == email && x.Password == password);

            if (user != null)
            {
                /*  HttpContext.Session.SetInt32("UserId", user.UserId);
                 HttpContext.Session.SetString("Role", user.Role); // 👈 ADD THIS*/
                HttpContext.Session.SetInt32(SessionHelper.UserId, user.CustomerId);
                   HttpContext.Session.SetString(SessionHelper.UserName, user.FullName);
                // 🔥 ROLE BASED REDIRECT
             /*   if (user.Role == "Admin")
                {
                    return RedirectToAction("AdminDashboard", "Admin");
                }*/

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid Email or Password";
            return View();
        }

        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AdminLogin(string username, string password)
        {
            if (username == "admin" && password == "1234")
            {
                HttpContext.Session.SetString("AdminAuth", "true");
                return RedirectToAction("Manage", "Booking");
            }

            ViewBag.Error = "Invalid admin login";
            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}