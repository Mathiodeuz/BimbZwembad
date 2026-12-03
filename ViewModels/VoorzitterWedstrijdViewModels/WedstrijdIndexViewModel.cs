namespace Zwemclub.ViewModels.VoorzitterWedstrijdViewModels
{
    public class WedstrijdIndexViewModel
    {
        public List<WedstrijdPerJaarViewModel> WedstrijdenPerJaar { get; set; } = [];
        public string? Zoekterm { get; set; }

        public int? GeselecteerdJaar { get; set; }

        public List<int> BeschikbareJaren { get; set; } = [];
    }
}
