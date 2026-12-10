using Microsoft.AspNetCore.Mvc;
using Zwemclub.Services.EmailService;
using Zwemclub.ViewModels.Mail;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Voorzitter")]
    public class MailController(IUnitOfWork unitOfWork) : Controller
    {
        
        public async Task<IActionResult> Index()
        {
            var sjablonen = await unitOfWork.Mails.GetAllAsync();
            var verzonden = await unitOfWork.VerzondenMails.GetAllAsync();

            
            

            var viewModel = new MailBeheerIndexViewModel
            {
                AantalSjablonen = sjablonen.Count(),
                AantalVerzondenMails = verzonden.Count()
            };

            return View(viewModel);
        }

        // SJABLONEN OVERZICHT

        [HttpGet]
        public async Task<IActionResult> Sjablonen()
        {
            var mails = await unitOfWork.Mails.GetAllAsync();

            var viewModel = mails
                .OrderBy(m => m.Naam)
                .Select(m => new MailSjabloonDetailsViewModel
                {
                    Id = m.Id,
                    Naam = m.Naam,
                    Onderwerp = m.Onderwerp,
                    Body = m.Body
                })
                .ToList();

            return View(viewModel);
        }

        

        

        // SJABLOON BEWERKEN

        [HttpGet]
        public async Task<IActionResult> Bewerken(int id)
        {
            var mail = await unitOfWork.Mails.GetByIdAsync<int>(id);

            if (mail == null)
                return NotFound();

            var viewModel = new MailSjabloonViewModel
            {
                Id = mail.Id,
                Naam = mail.Naam,
                Onderwerp = mail.Onderwerp,
                Body = mail.Body
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bewerken(
            int id, MailSjabloonViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var mail = await unitOfWork.Mails.GetByIdAsync<int>(id);

            if (mail == null)
                return NotFound();

            var mails = await unitOfWork.Mails.GetAllAsync();

            if (mails.Any(m =>
                m.Id != id &&
                string.Equals(m.Naam, model.Naam,
                    StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(
                    nameof(model.Naam),
                    "Er bestaat al een sjabloon met deze naam.");

                return View(model);
            }

            mail.Naam = model.Naam;
            mail.Onderwerp = model.Onderwerp;
            mail.Body = model.Body;

            unitOfWork.Mails.Update(mail);
            await unitOfWork.SaveChangesAsync();

            TempData["Succes"] = "Het sjabloon werd aangepast.";

            return RedirectToAction(nameof(Sjablonen));
        }

        // SJABLOON DETAILS

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var mail = await unitOfWork.Mails.GetByIdAsync<int>(id);

            if (mail == null)
                return NotFound();

            var viewModel = new MailSjabloonDetailsViewModel
            {
                Id = mail.Id,
                Naam = mail.Naam,
                Onderwerp = mail.Onderwerp,
                Body = mail.Body
            };

            return View(viewModel);
        }

        


        // VERZONDEN E-MAILS OVERZICHT

        [HttpGet]
        public async Task<IActionResult> Verzonden()
        {
            var mails = await unitOfWork.VerzondenMails.GetAllAsync();

            var viewModel = mails
                .OrderByDescending(m => m.VerzendDatum)
                .Select(m => new VerzondenMailViewModel
                {
                    Id = m.Id,
                    SjabloonNaam = m.SjabloonNaam,
                    Ontvanger = m.Ontvanger,
                    Onderwerp = m.Onderwerp,
                    VerzendDatum = m.VerzendDatum
                })
                .ToList();

            return View(viewModel);
        }

        // VERZONDEN E-MAIL DETAILS

        [HttpGet]
        public async Task<IActionResult> VerzondenDetails(int id)
        {
            var mail = await unitOfWork.VerzondenMails
                .GetByIdAsync<int>(id);

            if (mail == null)
                return NotFound();

            var viewModel = new VerzondenMailDetailsViewModel
            {
                Id = mail.Id,
                SjabloonNaam = mail.SjabloonNaam,
                Ontvanger = mail.Ontvanger,
                Onderwerp = mail.Onderwerp,
                Body = mail.Body,
                VerzendDatum = mail.VerzendDatum
            };

            return View(viewModel);
        }
    }
}
