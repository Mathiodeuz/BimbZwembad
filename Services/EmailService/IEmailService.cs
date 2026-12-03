

namespace Zwemclub.Services.EmailService
{
    public interface IEmailService
    {
        Task SendTemplateEmailAsync(
        string sjabloonNaam,
        string ontvanger,
        IReadOnlyDictionary<string, string>? vervangingen = null
    );
    }
}
