namespace Zwemclub.ViewModels.Trainer
{
    public class TrainerWedstrijdReeksViewModel
    {
        public int Id { get; set; }

        public string ReeksNaam { get; set; } = string.Empty;

        public string Geslacht { get; set; } = string.Empty;

        public string Startuur { get; set; } = string.Empty;

        public int MaxAantalInschrijvingen { get; set; }

        public int AantalInschrijvingen { get; set; }

        public int BeschikbarePlaatsen =>
            Math.Max(0, MaxAantalInschrijvingen - AantalInschrijvingen);
    }
}
