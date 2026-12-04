namespace Zwemclub.ViewModels.Trainer
{
    public class TrainerZwemmerDetailsViewModel
    {
        public CustomUser Zwemmer { get; set; } = null!;

        public bool HeeftDezeTrainer { get; set; }

        public IEnumerable<TrainerGroep> Historiek { get; set; }
            = [];

        public bool HeeftActieveTrainer { get; set; }
    }
}
