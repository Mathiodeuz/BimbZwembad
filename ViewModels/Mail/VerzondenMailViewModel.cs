namespace Zwemclub.ViewModels.Mail
{
    public class VerzondenMailViewModel
    {
        public int Id { get; set; }

        public string SjabloonNaam { get; set; } = string.Empty;

        public string Ontvanger { get; set; } = string.Empty;

        public string Onderwerp { get; set; } = string.Empty;

        public DateTime VerzendDatum { get; set; }
    }
}
