namespace Zwemclub.ViewModels.Trainer
{
    public class TrainerWedstrijdInschrijvingViewModel
    {
        public Wedstrijd Wedstrijd { get; set; } = null!;

        public IEnumerable<TrainerWedstrijdReeksViewModel> Reeksen { get; set; } = [];

        public int? GeselecteerdeReeksId { get; set; }

        public IEnumerable<TrainerZwemmerSelectieViewModel> Zwemmers { get; set; } = [];
    }
}

