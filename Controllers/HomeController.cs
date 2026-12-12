using Microsoft.AspNetCore.Mvc;

namespace Osni_CRUD.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
