using Microsoft.AspNetCore.Mvc;

namespace WebApplicationEduHome.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
