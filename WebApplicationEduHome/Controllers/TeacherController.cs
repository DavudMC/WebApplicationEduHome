using Microsoft.AspNetCore.Mvc;

namespace WebApplicationEduHome.Controllers
{
    public class TeacherController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
