using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace WebApplicationEduHome.Controllers
{
    public class HomeController : Controller
    {
       public IActionResult Index()
        {
            return View();
        }
    }
}
