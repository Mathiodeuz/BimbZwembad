namespace Zwemclub.ViewModels.VoorzitterWedstrijdViewModels
{
    public class WedstrijdPerJaarViewModel
    {
        public int Jaar { get; set; }

        public List<WedstrijdOverzichtViewModel> Wedstrijden { get; set; } = [];
    }
}
