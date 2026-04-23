using Microsoft.AspNetCore.Mvc;
using taskmanagementsystem.Models;
using System.Linq;

namespace taskmanagementsystem.Controllers
{
    public class TaskController : Controller
    {
        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tasks = _context.Tasks.ToList();
            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            task.Status = "Pending";
            _context.Tasks.Add(task);
            _context.SaveChanges();

            return RedirectToAction("Index", "Task");
        }

        public IActionResult Delete(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Task");
        }

        public IActionResult Complete(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task != null)
            {
                task.Status = "Completed";
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Task");
        }

        public IActionResult Edit(int id)
        {
            var task = _context.Tasks.Find(id);
            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TaskItem task)
        {
            _context.Tasks.Update(task);
            _context.SaveChanges();

            return RedirectToAction("Index", "Task");
        }
    }
}