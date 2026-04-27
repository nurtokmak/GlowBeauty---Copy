using Microsoft.AspNetCore.Mvc;
using GlowBeauty.Models;

namespace GlowBeauty.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("Username") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Username == "admin" && model.Password == "1234")
            {
                HttpContext.Session.SetString("Username", model.Username);
                HttpContext.Session.SetString("Role", "Admin");
                return RedirectToAction("Index", "Home");
            }

            if (model.Username == "staff" && model.Password == "1234")
            {
                HttpContext.Session.SetString("Username", model.Username);
                HttpContext.Session.SetString("Role", "Staff");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid username or password.";
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}