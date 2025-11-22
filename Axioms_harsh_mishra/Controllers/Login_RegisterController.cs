using Axioms_harsh_mishra.Data;
using Axioms_harsh_mishra.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Axioms_harsh_mishra.Controllers
{
    public class LoginLnadingpageController : Controller

    {
        private readonly AppDbContext _context;

        public LoginLnadingpageController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Register Page
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register User
        [HttpPost]
        public IActionResult Register(UserLogin u)
        {
            if (ModelState.IsValid)
            {
                _context.UserLogins.Add(u);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(u);
        }

        // GET: Login Page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login User
        [HttpPost]
        public IActionResult Login(UserLogin u)
        {
            var user = _context.UserLogins.FirstOrDefault(x =>
                x.Email.ToLower() == u.Email.ToLower() &&
                x.Password == u.Password
            );

            if (user != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Msg = "Invalid Email or Password";
            return View();
        }
    }
}
