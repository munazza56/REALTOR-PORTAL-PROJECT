using Microsoft.AspNetCore.Mvc;
using REALTOR_E_PROJECT.AppContext;
using REALTOR_E_PROJECT.Models;
using Microsoft.EntityFrameworkCore;

namespace REALTOR_E_PROJECT.Controllers
{
    public class MyController : Controller
    {
        private readonly MyDbContext _dbContext;

        public MyController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // 🏠 Home
        public IActionResult Index()
        {
            return View();
        }

        // 📝 Register (GET)
        public IActionResult Register()
        {
            return View();
        }

        // 📝 Register (POST)
        [HttpPost]
        public IActionResult Register(SignUp s)
        {
            if (!ModelState.IsValid)
                return View(s);

            _dbContext.Users.Add(s);
            _dbContext.SaveChanges();
            ModelState.Clear();

            // Redirect based on role
            if (s.Role == "agent" || s.Role == "seller")
                return RedirectToAction("Packages", "My");

            return RedirectToAction("SignIn");
        }

        
        [HttpGet]
        public IActionResult SignIn() => View();

       
        [HttpPost]
        public IActionResult SignIn(SignIn model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _dbContext.Users
                .FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
            {
                ViewBag.Error = "Invalid Email or Password";
                return View(model);
            }

            // ✅ Save user info in session
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetInt32("UserId", user.Id);

            // ✅ Redirect based on role
            if (user.Role == "admin")
                return RedirectToAction("Index", "Admin");

            if (user.Role == "agent")
                return RedirectToAction("AddAgentAds", "Agent");

            if (user.Role == "seller")
                return RedirectToAction("AddAds", "PrivateSeller");

            return RedirectToAction("Index", "My");
        }


        // ✅ LOGOUT ACTION
        public IActionResult Logout()
        {
            // Clears all session data (email, role, etc.)
            HttpContext.Session.Clear();

            // Optionally: Add a success message
            TempData["SuccessMessage"] = "✅ You have been logged out successfully.";

            // Redirect to SignIn page
            return RedirectToAction("SignIn", "My");
        }



        public IActionResult UserData()
        {
            if (HttpContext.Session.GetString("UserRole") != "admin")
                return RedirectToAction("SignIn", "My");

            var data = _dbContext.Users.ToList();
            return View(data);
        }

       
        public IActionResult Delete(int id)
        {
            var user = _dbContext.Users.Find(id);
            if (user != null)
            {
                _dbContext.Users.Remove(user);
                _dbContext.SaveChanges();
            }
            return RedirectToAction("UserData");
        }

       
        public IActionResult Packages()
        {
            return View();
        }

        
        public IActionResult FAQS()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Payment(string plan, decimal amount)
        {
            ViewBag.Plan = plan;
            ViewBag.Amount = amount;
            return View();
        }

        [HttpPost]
        public IActionResult Payment(Payment p)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Plan = p.Plan;
                ViewBag.Amount = p.Amount;
                return View(p);
            }

            // ✅ Save payment to database
            _dbContext.Payments.Add(p);
            _dbContext.SaveChanges();

            TempData["SuccessMessage"] = $"✅ Payment successful via {p.PaymentMethod} for {p.Plan} (${p.Amount})!";

            // ✅ Redirect to Dashboard after successful payment
            return RedirectToAction("Index", "My");
        }

        public IActionResult ViewUserPayment()
        {
            // ✅ Fetch all payments to display on dashboard
            var payments = _dbContext.Payments.ToList();
            return View(payments);
        }


        public IActionResult AgentAdsList()
        {
            var ads = _dbContext.Agents
                .Include(c => c.CategoryListing)
                .ToList();
            return View(ads);
        }

        public IActionResult SellerAdsList()
        {
            var ads = _dbContext.privateSellers
                .Include(c => c.CategoryListing)
                .ToList();
            return View(ads);
        }

      
        public IActionResult MortageCalculator()
        {
            return View();
        } 

       
        public IActionResult AgentAdDetail(int id)
        {
            var ad = _dbContext.Agents
                .Include(a => a.CategoryListing)
                .FirstOrDefault(a => a.Id == id);
            return View(ad);
        }

        public IActionResult SellerAdDetail(int id)
        {
            var ad = _dbContext.privateSellers
                .Include(s => s.CategoryListing)
                .FirstOrDefault(s => s.Id == id);
            return View(ad);
        }
    }
}
