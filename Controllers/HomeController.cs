using Microsoft.AspNetCore.Mvc;
using GlowBeauty.Models;
using System.Diagnostics;

namespace GlowBeauty.Controllers
{
    public class HomeController : Controller
    {
        private IActionResult? CheckLogin()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return null;
        }

        public IActionResult Index()
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            using var context = new AppDbContext();

            var customers = context.Customers.ToList();
            var appointments = context.Appointments.ToList();
            var services = context.Services.ToList();

            ViewBag.TotalCustomers = customers.Count;
            ViewBag.TotalAppointments = appointments.Count;

            ViewBag.TodayAppointments = appointments
                .Where(a => a.Date.Date == DateTime.Today)
                .ToList();

            decimal totalRevenue = 0;

            foreach (var appointment in appointments)
            {
                var service = services.FirstOrDefault(s => s.ServiceName == appointment.ServiceName);
                if (service != null)
                {
                    totalRevenue += service.Price;
                }
            }

            ViewBag.TotalRevenue = totalRevenue;

            return View();
        }

        public IActionResult Privacy()
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}