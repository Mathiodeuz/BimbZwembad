

namespace Zwemclub.Services.EmailService
{
    public interface IEmailService
    {
        Task SendTemplateEmailAsync(string sjabloonNaam,string ontvanger,IReadOnlyDictionary<string, string>? vervangingen = null);
        void ValideerSjabloon(string sjabloonNaam,string onderwerp,string body);
        Task SendQueuedEmailAsync(EmailQueue queuedEmail);
    }

}
