using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using REALTOR_E_PROJECT.AppContext;
using REALTOR_E_PROJECT.Models;

namespace REALTOR_E_PROJECT.Controllers
{
    public class AgentController : Controller
    {
        private readonly MyDbContext _dbContext;
        IWebHostEnvironment env;

        public AgentController(MyDbContext myDbContext, IWebHostEnvironment env)
        {
            _dbContext = myDbContext;
            this.env = env;
        }

        public IActionResult AgentAdsList(string search)
        {
            var ads = _dbContext.Agents
                .Include(c => c.CategoryListing)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                ads = ads.Where(a =>
                    a.Title.Contains(search) ||
                    a.Location.Contains(search) ||
                    a.CategoryListing.CategoryName.Contains(search));
            }

            ViewBag.Search = search;
            return View(ads.ToList());
        }

        public IActionResult AddAgentAds()
        {
            if (HttpContext.Session.GetString("UserRole") != "agent")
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
        public IActionResult AddAgentAds(AgentImage a)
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
            if (a.Photo != null)
            {
                string UploadFolder = Path.Combine(env.WebRootPath, "AgentImage");
                FileName = Guid.NewGuid().ToString() + "_" + a.Photo.FileName;

                string FilePath = Path.Combine(UploadFolder, FileName);
                a.Photo.CopyTo(new FileStream(FilePath, FileMode.Create));
            }
            Agent data = new Agent
            {
                Title = a.Title,
                Description = a.Description,
                Location = a.Location,
                Price = a.Price,
                Image = FileName,
                CreatedAt = a.CreatedAt,
                CategoryListingId = a.CategoryListingId,
                CategoryListing = a.CategoryListing,
            };



            _dbContext.Agents.Add(data);
            _dbContext.SaveChanges();
            ModelState.Clear();
            return RedirectToAction("ViewAgentAds");

        }

        public IActionResult ViewAgentAds()
        {
            var data = _dbContext.Agents.Include(a => a.CategoryListing).ToList();
            return View(data);
        }

        public IActionResult Delete(int Id)
        {
            var list = _dbContext.Agents.Find(Id);
            _dbContext.Agents.Remove(list);
            _dbContext.SaveChanges();
            return RedirectToAction("ViewAgentAds");


        }
    }
}

