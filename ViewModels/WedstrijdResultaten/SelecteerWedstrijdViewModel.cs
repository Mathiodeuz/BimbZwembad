namespace Zwemclub.ViewModels.WedstrijdResultaten
{
    public class SelecteerWedstrijdViewModel
    {
        public int WedstrijdId { get; set; }

        public int WedstrijdReeksId { get; set; }

        public List<Wedstrijd> Wedstrijden { get; set; } = new();

        public List<WedstrijdReeks> Reeksen { get; set; } = new();
    }
}
