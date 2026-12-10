using Microsoft.AspNetCore.Mvc;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Voorzitter")]
    public class BeheerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
