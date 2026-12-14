using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Text.Encodings.Web;


namespace Zwemclub.Services.EmailService
{
    public class EmailService(IConfiguration config,
        IUnitOfWork unitOfWork) : IEmailService
    {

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
                    $"Het e-mailsjabloon '{sjabloonNaam}' bestaat niet."
                );
            }

            // 2. Onderwerp en body voorbereiden
            var onderwerp = sjabloon.Onderwerp;
            var body = sjabloon.Body;

            if (vervangingen != null)
            {
                foreach (var vervanging in vervangingen)
                {
                    var placeholder = $"{{{{{vervanging.Key}}}}}";

                    onderwerp = onderwerp.Replace(
                        placeholder,
                        vervanging.Value
                    );

                    body = body.Replace(
                        placeholder,
                        HtmlEncoder.Default.Encode(vervanging.Value)
                    );
                }
            }

            // 3. E-mail opstellen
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

            // 4. E-mail versturen
            using var smtp = new SmtpClient();

            var host = config["MailSettings:Host"];
            var port = int.Parse(config["MailSettings:Port"]!);

            await smtp.ConnectAsync(
                host,
                port,
                SecureSocketOptions.None
            );

            try
            {
                await smtp.SendAsync(email);

                // 5. Verzendhistoriek opslaan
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
