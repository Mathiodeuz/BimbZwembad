namespace Zwemclub.ViewModels.VoorzitterWedstrijdViewModels
{
    public class WedstrijdReeksenViewModel
    {
        public int WedstrijdId { get; set; }

        public string WedstrijdNaam { get; set; } = string.Empty;

        public List<WedstrijdReeksOverzichtViewModel> Reeksen { get; set; } = [];
    }
}
