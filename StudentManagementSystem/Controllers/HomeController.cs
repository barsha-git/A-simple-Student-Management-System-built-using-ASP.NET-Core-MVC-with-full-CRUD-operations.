using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using StudentManagementSystem.Model;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementSystem.Controllers
{
 public class HomeController : Controller
 {
 private readonly ILogger<HomeController> _logger;
 private readonly ApplicationDBcontext _context;
        public HomeController(ILogger<HomeController> logger, ApplicationDBcontext context)
        {
            _logger = logger;
            _context = context;
        }

 public async Task<IActionResult> Index()
 {
            int totalStudents = await _context.Students.CountAsync();
            ViewBag.TotalStudents = totalStudents;
            return View();
 }

 public IActionResult Privacy()
 {
 return View();
 }

 public IActionResult Error()
 {
 var model = new StudentManagementSystem.Model.ErrorModel
 {
 RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
 };
 return View("Error", model);
 }
 }
}
