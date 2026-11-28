namespace Zwemclub.ViewModels.Wedstrijden
{
    public class WedstrijdOverzichtViewModel
    {
        public int GekozenJaar { get; set; }
        public List<int> Jaren { get; set; } = [];
        public List<WedstrijdItemViewModel> Wedstrijden { get; set; } = [];
    }

    public class WedstrijdItemViewModel
    {
        public int Id { get; set; }
        public string Naam { get; set; } = string.Empty;
        public DateOnly Datum { get; set; }
        public string Plaats { get; set; } = string.Empty;
        public string? UrlWedstrijd { get; set; }
        public List<ReeksViewModel> Reeksen { get; set; } = [];

        public bool IsAfgelopen => Datum < DateOnly.FromDateTime(DateTime.Today);
    }

    public class ReeksViewModel
    {
        public string Naam { get; set; } = string.Empty;
        public string Geslacht { get; set; } = string.Empty;
        public string Startuur { get; set; } = string.Empty;
        public List<DeelnemerViewModel> Deelnemers { get; set; } = [];
    }

    public class DeelnemerViewModel
    {
        public string Voornaam { get; set; } = string.Empty;
        public string Naam { get; set; } = string.Empty;
        public string? Tijd { get; set; }
        public string? Plaats { get; set; }
    }
}