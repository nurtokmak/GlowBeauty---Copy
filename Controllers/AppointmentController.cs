using Microsoft.AspNetCore.Mvc;
using GlowBeauty.Models;

namespace GlowBeauty.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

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

            SeedServicesIfEmpty();

            var appointments = _context.Appointments.ToList();
            return View(appointments);
        }

        public static List<Appointment> GetAppointments()
        {
            using var context = new AppDbContext();
            return context.Appointments.ToList();
        }

        public static List<ServiceItem> GetServices()
        {
            using var context = new AppDbContext();

            if (!context.Services.Any())
            {
                context.Services.AddRange(
                    new ServiceItem { ServiceName = "Haircut", Price = 250 },
                    new ServiceItem { ServiceName = "Makeup", Price = 500 },
                    new ServiceItem { ServiceName = "Manicure", Price = 200 },
                    new ServiceItem { ServiceName = "Pedicure", Price = 220 },
                    new ServiceItem { ServiceName = "Skin Care", Price = 450 }
                );

                context.SaveChanges();
            }

            return context.Services.ToList();
        }

        private void SeedServicesIfEmpty()
        {
            if (!_context.Services.Any())
            {
                _context.Services.AddRange(
                    new ServiceItem { ServiceName = "Haircut", Price = 250 },
                    new ServiceItem { ServiceName = "Makeup", Price = 500 },
                    new ServiceItem { ServiceName = "Manicure", Price = 200 },
                    new ServiceItem { ServiceName = "Pedicure", Price = 220 },
                    new ServiceItem { ServiceName = "Skin Care", Price = 450 }
                );

                _context.SaveChanges();
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            SeedServicesIfEmpty();

            ViewBag.Customers = CustomerController.GetCustomers();
            ViewBag.Services = _context.Services.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            SeedServicesIfEmpty();

            if (!ModelState.IsValid)
            {
                ViewBag.Customers = CustomerController.GetCustomers();
                ViewBag.Services = _context.Services.ToList();
                return View(appointment);
            }

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}