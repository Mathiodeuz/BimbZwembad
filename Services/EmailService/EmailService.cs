using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;


namespace Zwemclub.Services.EmailService
{
    public class EmailService(IConfiguration config,
        IUnitOfWork unitOfWork,ILogger<EmailService> logger) : IEmailService
    {
        private static readonly Dictionary<string, string[]> VerplichteVelden =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["WWReset"] = ["Naam", "WachtwoordResetLink"],
            ["WachtwoordInstellenZwemmer"] = ["Voornaam", "Naam", "UniekNummer","Email","WachtwoordLink"],
            ["TrainerWedstrijdNotificatie"] = ["Wedstrijd", "WedstrijdDatum", "DeadlineInschrijven", "Locatie","Adres","WedstrijdUrl"],
            ["AnnuleringWedstrijdTrainer"] = ["ZwemmerNaam", "WedstrijdNaam", "WedstrijdDatum", "Reeks", "Locatie", "AnnuleringDatum", "Reden"],
            ["AnnuleringWedstrijdVoogd"] = ["ZwemmerNaam", "WedstrijdNaam", "WedstrijdDatum", "Reeks", "Locatie", "AnnuleringDatum", "Reden", "Voornaam"],
            ["InschrijvingWedstrijd"] = ["Voornaam", "WedstrijdNaam", "ReeksNaam", "DatumWedstrijd", "Startuur", "Locatie"],
            ["InschrijvingWedstrijdDefinitief"] = ["Voornaam", "WedstrijdNaam", "ReeksNaam", "DatumWedstrijd", "Startuur", "Locatie"],
            ["InschrijvingWedstrijdVoogd"] = ["Voornaam", "WedstrijdNaam", "ReeksNaam", "DatumWedstrijd", "Startuur", "Locatie"],
            ["InschrijvingWedstrijdDefinitiefVoogd"] = ["Voornaam", "WedstrijdNaam", "ReeksNaam", "DatumWedstrijd", "Startuur", "Locatie"]
        };


        public async Task SendTemplateEmailAsync(
            string sjabloonNaam,
            string ontvanger,
            IReadOnlyDictionary<string, string>? vervangingen = null)
        {
            // 1. Sjabloon ophalen
            var sjablonen = await unitOfWork.Mails.GetAllAsync();

            var sjabloon = sjablonen.FirstOrDefault(m =>
                m.IsSjabloon &&
                string.Equals(
                    m.Naam,
                    sjabloonNaam,
                    StringComparison.OrdinalIgnoreCase
                ));

            if (sjabloon == null)
            {
                throw new InvalidOperationException(
                    $"Het e-mailsjabloon '{sjabloonNaam}' bestaat niet.");
            }

            // 2. Onderwerp en body voorbereiden
            var onderwerp = sjabloon.Onderwerp;
            var body = sjabloon.Body;

            

            // 3. Controleren op ontbrekende dynamische velden
            var gebruikteVelden = Regex.Matches(
                    onderwerp + " " + body,
                    @"\{\{(.*?)\}\}")
                .Select(m => m.Groups[1].Value.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var ontbrekendeVelden = gebruikteVelden
                .Where(veld =>
                    vervangingen == null ||
                    !vervangingen.Keys.Any(key =>
                        string.Equals(
                            key,
                            veld,
                            StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (ontbrekendeVelden.Any())
            {
                throw new InvalidOperationException(
                    $"Het e-mailsjabloon '{sjabloonNaam}' bevat ontbrekende " +
                    $"dynamische velden: {string.Join(", ", ontbrekendeVelden)}.");
            }

            // 4. Dynamische velden vervangen
            if (vervangingen != null)
            {
                foreach (var vervanging in vervangingen)
                {
                    var placeholder = $"{{{{{vervanging.Key}}}}}";

                    onderwerp = onderwerp.Replace(
                        placeholder,
                        vervanging.Value,
                        StringComparison.OrdinalIgnoreCase
                    );

                    body = body.Replace(
                        placeholder,
                        HtmlEncoder.Default.Encode(vervanging.Value),
                        StringComparison.OrdinalIgnoreCase
                    );
                }
            }

            // 5. E-mail opstellen
            var email = new MimeMessage();

            email.From.Add(
                MailboxAddress.Parse(config["MailSettings:From"]!)
            );

            email.To.Add(MailboxAddress.Parse(ontvanger));

            email.Subject = onderwerp;

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = body
            };

            // 6. E-mail versturen
            using var smtp = new SmtpClient();

            var host = config["MailSettings:Host"];
            var port = int.Parse(config["MailSettings:Port"]!);

            try
            {
                await smtp.ConnectAsync(
                    host,
                    port,
                    SecureSocketOptions.None
                );

                await smtp.SendAsync(email);

                // 7. Verzendhistoriek opslaan
                var verzondenMail = new VerzondenMail
                {
                    SjabloonNaam = sjabloon.Naam,
                    Ontvanger = ontvanger,
                    Onderwerp = onderwerp,
                    Body = body,
                    VerzendDatum = DateTime.UtcNow
                };

                await unitOfWork.VerzondenMails.AddAsync(verzondenMail);

                await unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "E-mail verzenden naar {Ontvanger} is mislukt.",
                    ontvanger
                );

                var queueMail = new EmailQueue
                {
                    SjabloonNaam = sjabloon.Naam,
                    Ontvanger = ontvanger,
                    Onderwerp = onderwerp,
                    Body = body,
                    AangemaaktOp = DateTime.UtcNow,
                    VolgendePoging = DateTime.UtcNow.AddMinutes(5),
                    AantalPogingen = 0,
                    LaatsteFoutmelding = ex.Message,
                    IsVerzonden = false
                };

                await unitOfWork.EmailQueues.AddAsync(queueMail);
                await unitOfWork.SaveChangesAsync();

                // De e-mail is opgeslagen om later opnieuw te proberen.
                // De fout wordt hier niet opnieuw doorgegeven.
            }
            finally
            {
                if (smtp.IsConnected)
                {
                    await smtp.DisconnectAsync(true);
                }
            }
        }



        public void ValideerSjabloon(
        string sjabloonNaam,
        string onderwerp,
        string body)
        {
            if (!VerplichteVelden.TryGetValue(
                sjabloonNaam, out var verplichteVelden))
            {
                throw new InvalidOperationException(
                    $"Voor het sjabloon '{sjabloonNaam}' zijn geen verplichte velden gedefinieerd.");
            }

            var aanwezigeVelden = Regex.Matches(
                    onderwerp + " " + body,
                    @"\{\{(.*?)\}\}")
                .Select(m => m.Groups[1].Value.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var ontbrekendeVelden = verplichteVelden
                .Where(veld => !aanwezigeVelden.Contains(veld))
                .ToList();

            if (ontbrekendeVelden.Any())
            {
                throw new InvalidOperationException(
                    $"De volgende verplichte dynamische velden ontbreken: {string.Join(", ", ontbrekendeVelden)}.");
            }
        }

        public async Task SendQueuedEmailAsync(EmailQueue queuedEmail)
        {
            var email = new MimeMessage();

            email.From.Add(
                MailboxAddress.Parse(config["MailSettings:From"]!)
            );

            email.To.Add(
                MailboxAddress.Parse(queuedEmail.Ontvanger)
            );

            email.Subject = queuedEmail.Onderwerp;

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = queuedEmail.Body
            };

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync(
                    config["MailSettings:Host"],
                    int.Parse(config["MailSettings:Port"]!),
                    SecureSocketOptions.None
                );

                await smtp.SendAsync(email);

                var verzondenMail = new VerzondenMail
                {
                    SjabloonNaam = queuedEmail.SjabloonNaam,
                    Ontvanger = queuedEmail.Ontvanger,
                    Onderwerp = queuedEmail.Onderwerp,
                    Body = queuedEmail.Body,
                    VerzendDatum = DateTime.UtcNow
                };

                await unitOfWork.VerzondenMails.AddAsync(verzondenMail);
                await unitOfWork.SaveChangesAsync();
            }
            finally
            {
                if (smtp.IsConnected)
                {
                    await smtp.DisconnectAsync(true);
                }
            }
        }
    }
}
