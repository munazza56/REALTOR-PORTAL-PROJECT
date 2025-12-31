using System.Drawing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using REALTOR_E_PROJECT.AppContext;
using REALTOR_E_PROJECT.Models;

namespace REALTOR_E_PROJECT.Controllers
{
    public class PrivateSellerController : Controller
    {
        private readonly MyDbContext _dbContext;
        IWebHostEnvironment env;


        public PrivateSellerController(MyDbContext myDbContext, IWebHostEnvironment env)
        {
            _dbContext = myDbContext;
            this.env = env;
        }

        public IActionResult SellerAdsList(string search)
        {
            var ads = _dbContext.privateSellers
                 .Include(c => c.CategoryListing)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                ads = ads.Where(s =>
                    s.Title.Contains(search) ||
                    s.Location.Contains(search) ||
                    s.CategoryListing.CategoryName.Contains(search));
            }

            ViewBag.Search = search;
            return View(ads.ToList());
        }
        public IActionResult AddAds()
        {
            if (HttpContext.Session.GetString("UserRole") != "seller")
                return RedirectToAction("SignIn", "My");
            ViewBag.CategoryListings = new SelectList(
                _dbContext.CategoryListings
                .Select(c => new { c.Id, Display = c.CategoryName + "-" + c.ListingName })
                .ToList(),
                "Id",
                "Display"

             );

            return View();
        }
        [HttpPost]
        public IActionResult AddAds(SellerImage p)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryListings = new SelectList(
                _dbContext.CategoryListings
                .Select(c => new { c.Id, Display = c.CategoryName + "-" + c.ListingName })
                .ToList(),
                    "Id",
                    "Display"
            );
            }
            string FileName = "";
            if (p.Photo != null)
            {
                string UploadFolder = Path.Combine(env.WebRootPath, "SellerImages");
                FileName = Guid.NewGuid().ToString() + "_" + p.Photo.FileName;

                string FilePath = Path.Combine(UploadFolder, FileName);
                p.Photo.CopyTo(new FileStream(FilePath, FileMode.Create));
            }
            PrivateSeller data = new PrivateSeller
            {
                Title = p.Title,
                Description = p.Description,
                Location = p.Location,
                Price = p.Price,
                Image = FileName,
                CreatedAt = p.CreatedAt,
                CategoryListingId = p.CategoryListingId,
                CategoryListing = p.CategoryListing,

            };

            _dbContext.privateSellers.Add(data);
            _dbContext.SaveChanges();
            ModelState.Clear();
            return View();
        }
        public IActionResult UserAds()
        {
            var data = _dbContext.privateSellers.ToList();
            return View(data);
        }
        public IActionResult Delete(int Id)
        {
            var list = _dbContext.privateSellers.Find(Id);
            _dbContext.privateSellers.Remove(list);
            _dbContext.SaveChanges();
            return RedirectToAction("UserAds");


        }
    }
}
