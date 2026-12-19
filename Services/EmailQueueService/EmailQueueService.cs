using Zwemclub.Models;
using Zwemclub.Services.EmailService;

namespace Zwemclub.Services.EmailQueueService
{
    public class EmailQueueService(
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        ILogger<EmailQueueService> logger
    ) : IEmailQueueService
    {
        private const int MaxPogingen = 5;

        public async Task VerwerkWachtrijAsync()
        {
            var emails = await unitOfWork.EmailQueues.GetAllAsync();

            var openstaandeEmails = emails
                .Where(e =>
                    !e.IsVerzonden &&
                    e.AantalPogingen < MaxPogingen &&
                    e.VolgendePoging <= DateTime.UtcNow)
                .ToList();

            foreach (var email in openstaandeEmails)
            {
                try
                {
                    await emailService.SendQueuedEmailAsync(email);

                    email.IsVerzonden = true;
                    email.LaatstePoging = DateTime.UtcNow;
                    email.LaatsteFoutmelding = null;

                    unitOfWork.EmailQueues.Update(email);

                    await unitOfWork.SaveChangesAsync();

                    logger.LogInformation(
                        "E-mail naar {Ontvanger} succesvol opnieuw verzonden.",
                        email.Ontvanger
                    );
                }
                catch (Exception ex)
                {
                    email.AantalPogingen++;
                    email.LaatstePoging = DateTime.UtcNow;
                    email.LaatsteFoutmelding = ex.Message;

                    // Wachttijd tussen nieuwe pogingen
                    var wachttijd = email.AantalPogingen switch
                    {
                        1 => TimeSpan.FromMinutes(5),
                        2 => TimeSpan.FromMinutes(15),
                        3 => TimeSpan.FromHours(1),
                        4 => TimeSpan.FromHours(6),
                        _ => TimeSpan.FromHours(24)
                    };

                    email.VolgendePoging = DateTime.UtcNow.Add(wachttijd);

                    unitOfWork.EmailQueues.Update(email);

                    await unitOfWork.SaveChangesAsync();

                    logger.LogError(
                        ex,
                        "Opnieuw verzenden van e-mail naar {Ontvanger} mislukt. Poging {Poging}/{MaxPogingen}.",
                        email.Ontvanger,
                        email.AantalPogingen,
                        MaxPogingen
                    );
                }
            }
        }
    }
}
