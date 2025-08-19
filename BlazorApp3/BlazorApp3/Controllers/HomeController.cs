using Microsoft.AspNetCore.Mvc;
namespace BlazorApp3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }

}
