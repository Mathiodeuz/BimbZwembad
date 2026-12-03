namespace Zwemclub.ViewModels.Mail
{
    public class MailSjabloonDetailsViewModel
    {
        public int Id { get; set; }

        public string Naam { get; set; } = string.Empty;

        public string Onderwerp { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;
    }
}
