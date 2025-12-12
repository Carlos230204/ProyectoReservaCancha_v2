using Microsoft.AspNetCore.Mvc;

namespace ReservaCancha.Web.Controllers
{
    public class AdminController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}