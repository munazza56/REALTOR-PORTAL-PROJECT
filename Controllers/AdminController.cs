using Microsoft.AspNetCore.Mvc;
using REALTOR_E_PROJECT.AppContext;
using REALTOR_E_PROJECT.Models;

namespace REALTOR_E_PROJECT.Controllers
{
    public class AdminController : Controller
    {
        private readonly MyDbContext _dbContext;

        public AdminController(MyDbContext myDbContext)
        {
            _dbContext = myDbContext;
        }

        private bool IsAdminLoggedIn()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "admin";
        }


        public IActionResult Index()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("SignIn", "My");

            return View();
        }

        public IActionResult ListingCategory()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("SignIn", "My");

            return View();
        }
        [HttpPost]
        public IActionResult ListingCategory(CategoryListing c)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("SignIn", "My");

            if (ModelState.IsValid)
            {
                _dbContext.CategoryListings.Add(c);
                _dbContext.SaveChanges();
                ModelState.Clear();
                ViewBag.Message = "✅ Category successfully added!";
            }

            return View();
        }


        public IActionResult Fetch()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("SignIn", "My");

            var data = _dbContext.CategoryListings.ToList();
            return View(data);
        }

      
        public IActionResult Delete(int Id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("SignIn", "My");

            var data = _dbContext.CategoryListings.Find(Id);
            if (data != null)
            {
                _dbContext.CategoryListings.Remove(data);
                _dbContext.SaveChanges();
            }
            return RedirectToAction("Fetch");
        }
    }
}
