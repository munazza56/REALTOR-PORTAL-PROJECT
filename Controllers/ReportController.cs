using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using REALTOR_E_PROJECT.AppContext;
using REALTOR_E_PROJECT.Models;
using System.Linq;

namespace REALTOR_E_PROJECT.Controllers
{
    public class ReportController : Controller
    {
        private readonly MyDbContext _dbContext;

        public ReportController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ✅ Dashboard / Report Summary
        public IActionResult Index()
        {
            // Count users by role — ensure lowercase comparison
            ViewBag.TotalAgents = _dbContext.Users.Count(u => u.Role.ToLower().Trim() == "agent");
            ViewBag.TotalSellers = _dbContext.Users.Count(u => u.Role.ToLower().Trim() == "seller");

            // Count listings and payments
            ViewBag.TotalListings = _dbContext.CategoryListings.Count();
            ViewBag.TotalPayments = _dbContext.Payments.Count();

            // Calculate total payment amount
            ViewBag.TotalAmount = _dbContext.Payments.Sum(p => (decimal?)p.Amount) ?? 0;

            // ✅ Show 10 most recent payments
            var payments = _dbContext.Payments
                .OrderByDescending(p => p.PaymentDate)
                .Take(10)
                .ToList();

            return View(payments);
        }

        // ✅ Full Payment History
        public IActionResult PaymentHistory()
        {
            var payments = _dbContext.Payments
                .OrderByDescending(p => p.PaymentDate)
                .ToList();
            return View(payments);
        }

        // ✅ Seller Ads Report
        public IActionResult SellerAdsReport()
        {
            var ads = _dbContext.privateSellers
                .Include(s => s.CategoryListing)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();
            return View(ads);
        }

        // ✅ Agent Ads Report
        public IActionResult AgentAdsReport()
        {
            var ads = _dbContext.Agents
                .Include(a => a.CategoryListing)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();
            return View(ads);
        }
    }
}