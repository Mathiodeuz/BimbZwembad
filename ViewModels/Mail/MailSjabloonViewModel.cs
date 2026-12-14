namespace Zwemclub.ViewModels.Mail
{
    public class MailSjabloonViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naam is verplicht.")]
        [MaxLength(256)]
        public string Naam { get; set; } = string.Empty;

        [Required(ErrorMessage = "Onderwerp is verplicht.")]
        [MaxLength(256)]
        public string Onderwerp { get; set; } = string.Empty;

        [Required(ErrorMessage = "Inhoud is verplicht.")]
        [MaxLength(2000)]
        public string Body { get; set; } = string.Empty;
    }
}
