using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationEduHome.Contexts;
using WebApplicationEduHome.Helpers;
using WebApplicationEduHome.Models;
using WebApplicationEduHome.ViewModels.CourseViewModels;

namespace WebApplicationEduHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public CourseController(AppDbContext context,IWebHostEnvironment environment)
        {
            _environment = environment;
            _context = context;
            _folderPath = Path.Combine(_environment.WebRootPath, "img","course");
        }
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses.Select(x=> new CourseGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImagePath = x.ImagePath
            }).ToListAsync();
            return View(courses);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CourseCreateVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }
            if(!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("image", "Bura sadece image tipinden data daxil edile biler!");
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("image", "Bura sadece max 2 mb-liq image tipinden data daxil edile biler!");
                return View(vm);
            }
            string uniquefileName = await vm.Image.FileUploadAsync(_folderPath); 
            Course course = new()
            {
                Name = vm.Name,
                Description = vm.Description,
                ImagePath = uniquefileName
            };
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var existCourse = await _context.Courses.FindAsync(id);
            if(existCourse == null)
            {
                return NotFound();
            }
            _context.Courses.Remove(existCourse);
            await _context.SaveChangesAsync();
            string deletedImagePath = Path.Combine(_folderPath, existCourse.ImagePath);
            ExtensionMethods.FileDelete(deletedImagePath);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if(course == null)
            {
                return NotFound();
            }
            CourseUpdateVM updateVM = new()
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
            };
            return View(updateVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(CourseUpdateVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }
            if (!vm.Image?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("image", "Bura sadece image tipinden data daxil edile biler!");
                return View(vm);
            }
            if (!vm.Image?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("image", "Bura sadece max 2 mb-liq image tipinden data daxil edile biler!");
                return View(vm);
            }
            var isexistCourse = await _context.Courses.FindAsync(vm.Id);
            if(isexistCourse == null)
            {
                return BadRequest();
            }
            isexistCourse.Id = vm.Id;
            isexistCourse.Description = vm.Description;
            isexistCourse.Name = vm.Name;
            if(vm.Image is { })
            {
                string imagePath = await vm.Image.FileUploadAsync(_folderPath);
                string oldimagePath = Path.Combine(_folderPath, isexistCourse.ImagePath);
                ExtensionMethods.FileDelete(oldimagePath);
                isexistCourse.ImagePath = imagePath;
            }
            _context.Courses.Update(isexistCourse);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
