using Microsoft.AspNetCore.Mvc;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Trainer")]
    public class TrainerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
