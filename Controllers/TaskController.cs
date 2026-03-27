using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Models;
using System.Linq;

namespace TaskManagementApp.Controllers
{
    public class TaskController : Controller
    {   

// CREATE - GET
public IActionResult Create()
{
    return View();
}

// CREATE - POST
[HttpPost]
public IActionResult Create(TaskItem task)
{
    if (ModelState.IsValid)
    {
        _context.Tasks.Add(task);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
    return View(task);
}

// EDIT - GET
public IActionResult Edit(int id)
{
    var task = _context.Tasks.Find(id);
    if (task == null) return NotFound();
    return View(task);
}

// EDIT - POST
[HttpPost]
public IActionResult Edit(TaskItem task)
{
    if (ModelState.IsValid)
    {
        _context.Tasks.Update(task);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
    return View(task);
}

// DELETE
public IActionResult Delete(int id)
{
    var task = _context.Tasks.Find(id);
    if (task != null)
    {
        _context.Tasks.Remove(task);
        _context.SaveChanges();
    }
    return RedirectToAction("Index");
}
        private readonly ApplicationDbContext _context;

        public TaskController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tasks = _context.Tasks.ToList();
            return View(tasks);
        }
    }
}