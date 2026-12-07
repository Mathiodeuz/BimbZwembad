namespace Zwemclub.ViewModels.WedstrijdResultaten
{
    public class WedstrijdResultatenViewModel
    {
        public int WedstrijdId { get; set; }

        public int WedstrijdReeksId { get; set; }

        public string WedstrijdNaam { get; set; } = string.Empty;

        public string ReeksNaam { get; set; } = string.Empty;

        public List<ResultaatInvoerViewModel> Resultaten { get; set; } = [];
    }
}
