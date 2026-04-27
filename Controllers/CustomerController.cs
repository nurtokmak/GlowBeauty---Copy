using Microsoft.AspNetCore.Mvc;
using GlowBeauty.Models;

namespace GlowBeauty.Controllers
{
    public class CustomerController : Controller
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

        private void SeedCustomersIfEmpty()
        {
            if (!_context.Customers.Any())
            {
                _context.Customers.AddRange(
                    new Customer { FullName = "Ali Yılmaz", PhoneNumber = "5551234567", Email = "ali@mail.com" },
                    new Customer { FullName = "Ayşe Demir", PhoneNumber = "5559876543", Email = "ayse@mail.com" }
                );

                _context.SaveChanges();
            }
        }

        public IActionResult Index()
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            SeedCustomersIfEmpty();

            var customers = _context.Customers.ToList();
            return View(customers);
        }

        public static List<Customer> GetCustomers()
        {
            using var context = new AppDbContext();

            if (!context.Customers.Any())
            {
                context.Customers.AddRange(
                    new Customer { FullName = "Ali Yılmaz", PhoneNumber = "5551234567", Email = "ali@mail.com" },
                    new Customer { FullName = "Ayşe Demir", PhoneNumber = "5559876543", Email = "ayse@mail.com" }
                );

                context.SaveChanges();
            }

            return context.Customers.ToList();
        }

        [HttpGet]
        public IActionResult Create()
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            SeedCustomersIfEmpty();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            _context.Customers.Add(customer);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            var customer = _context.Customers.FirstOrDefault(x => x.Id == id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        public IActionResult Edit(Customer updatedCustomer)
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            if (!ModelState.IsValid)
            {
                return View(updatedCustomer);
            }

            var customer = _context.Customers.FirstOrDefault(x => x.Id == updatedCustomer.Id);

            if (customer == null)
            {
                return NotFound();
            }

            customer.FullName = updatedCustomer.FullName;
            customer.PhoneNumber = updatedCustomer.PhoneNumber;
            customer.Email = updatedCustomer.Email;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var auth = CheckLogin();
            if (auth != null) return auth;

            var customer = _context.Customers.FirstOrDefault(x => x.Id == id);

            if (customer == null)
            {
                return NotFound();
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}