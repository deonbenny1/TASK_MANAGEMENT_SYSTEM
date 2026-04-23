using Microsoft.AspNetCore.Mvc;
using taskmanagementsystem.Models;
using System.Linq;

namespace taskmanagementsystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Total = _context.Tasks.Count();
            ViewBag.Completed = _context.Tasks.Count(x => x.Status == "Completed");
            ViewBag.Pending = _context.Tasks.Count(x => x.Status == "Pending");
            ViewBag.Overdue = 0;

            return View();
        }
    }
}