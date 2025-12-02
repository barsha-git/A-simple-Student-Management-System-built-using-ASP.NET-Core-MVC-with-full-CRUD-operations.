using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Model;

namespace StudentManagementSystem.Controllers
{
 [Authorize]
 public class StudentController : Controller
 {
 private readonly ApplicationDBcontext _context;

 public StudentController(ApplicationDBcontext context)
 {
 _context = context;
 }

 [Authorize(Roles = "Admin,Teacher")]
 public async Task<ActionResult> Index(string? search, int page =1)
 {
 var q = _context.Students.AsQueryable();
 if (!String.IsNullOrEmpty(search))
 {
 q = q.Where(s => s.FullName.Contains(search) || s.Email.Contains(search) || s.EnrollmentNumber.Contains(search));
 }
 var model = await q.OrderBy(s => s.FullName).ToListAsync();
 return View(model);
 }
//details of student
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<IActionResult> Details(int? id)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id); //find garne
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [Authorize(Roles = "Admin,Teacher")]
 public IActionResult Create() => View();

 [HttpPost]
 [ValidateAntiForgeryToken]
 [Authorize(Roles = "Admin,Teacher")]
 public async Task<IActionResult> Create(Student student)
 {
 if (!ModelState.IsValid) return View(student);
 _context.Students.Add(student);
 await _context.SaveChangesAsync();
 return RedirectToAction(nameof(Index));
 }

 [Authorize(Roles ="Admin,Teacher")]
 public async Task<IActionResult> Edit(int? id)
 {
 if (id == null) return NotFound();
 var student = await _context.Students.FindAsync(id);
 if(student == null) return NotFound();
 return View(student);
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 [Authorize(Roles = "Admin,Teacher")]
 public async Task<IActionResult> Edit(int id, Student student)
 {
 if (id != student.Id) return NotFound();
 if(!ModelState.IsValid) return View(student);
 _context.Students.Update(student);
 await _context.SaveChangesAsync();
 return RedirectToAction(nameof(Index));
 }

 [Authorize(Roles ="Admin,Teacher")]
 public async Task<IActionResult> Delete(int? id)
 {
 if (id == null) return NotFound();
 var student = await _context.Students.FindAsync(id);
 if (student == null) return NotFound();
 return View(student);
 }

 [HttpPost, ActionName("Delete")]
 [ValidateAntiForgeryToken]
 [Authorize(Roles = "Admin, Teacher")]
 public async Task<IActionResult> DeleteConfirmed(int id)
 {
 var student = await _context.Students.FindAsync(id);
 if (student == null) return NotFound();
 _context.Students.Remove(student);
 await _context.SaveChangesAsync();
 return RedirectToAction(nameof(Index));
 }
 }
}
