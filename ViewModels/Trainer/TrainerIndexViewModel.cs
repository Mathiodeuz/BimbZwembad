namespace Zwemclub.ViewModels.Trainer
{
    public class TrainerIndexViewModel
    {
        public IEnumerable<CustomUser> MijnZwemmers { get; set; }
           = [];

        public IEnumerable<CustomUser> BeschikbareZwemmers { get; set; }
            = [];
    }
}
