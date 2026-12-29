using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zwemclub.Models;
using Zwemclub.ViewModels.Trainer;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Voorzitter")]
    public class TrainerBeheerController(
        UserManager<CustomUser> userManager) : Controller
    {
        private const string SessionKey = "ActieveTrainerId";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var trainers = await userManager.GetUsersInRoleAsync("Trainer");

            var viewModel = new TrainerBeheerIndexViewModel
            {
                Trainers = trainers
                    .Where(t => t.IsActief && t.IsVerwijderd != true)
                    .OrderBy(t => t.Naam)
                    .ThenBy(t => t.Voornaam)
                    .Select(t => new TrainerBeheerItemViewModel
                    {
                        Id = t.Id,
                        Voornaam = t.Voornaam ?? string.Empty,
                        Naam = t.Naam ?? string.Empty,
                        Email = t.Email
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Selecteer(string trainerId)
        {
            if (string.IsNullOrWhiteSpace(trainerId))
                return RedirectToAction(nameof(Index));

            var trainer = await userManager.FindByIdAsync(trainerId);

            if (trainer == null ||
                !trainer.IsActief ||
                trainer.IsVerwijderd == true ||
                !await userManager.IsInRoleAsync(trainer, "Trainer"))
            {
                TempData["Foutmelding"] = "Deze trainer kan niet geselecteerd worden.";
                return RedirectToAction(nameof(Index));
            }

            HttpContext.Session.SetString(SessionKey, trainer.Id);

            return RedirectToAction("Dashboard", "Trainer");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Stoppen()
        {
            HttpContext.Session.Remove(SessionKey);

            return RedirectToAction("Index", "Beheer");
        }
    }
}