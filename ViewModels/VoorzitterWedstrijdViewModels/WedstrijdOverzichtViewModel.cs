namespace Zwemclub.ViewModels.VoorzitterWedstrijdViewModels
{
    public class WedstrijdOverzichtViewModel
    {
        public int Id { get; set; }
        public string Naam { get; set; } = string.Empty;
        public DateOnly Datum { get; set; }
        public DateTime DeadlineInschrijven { get; set; }
        public string PlaatsNaam { get; set; } = string.Empty;
    }
}
