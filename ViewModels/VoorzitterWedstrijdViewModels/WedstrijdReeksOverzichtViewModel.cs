namespace Zwemclub.ViewModels.VoorzitterWedstrijdViewModels
{
    public class WedstrijdReeksOverzichtViewModel
    {
        public int Id { get; set; }

        public string ReeksType { get; set; } = string.Empty;

        public string Geslacht { get; set; } = string.Empty;

        public string Startuur { get; set; } = string.Empty;

        public int MaxAantalInschrijvingen { get; set; }

        public int AantalInschrijvingen { get; set; }
    }
}
