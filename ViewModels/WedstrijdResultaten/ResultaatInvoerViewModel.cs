namespace Zwemclub.ViewModels.WedstrijdResultaten
{
    public class ResultaatInvoerViewModel
    {
        public int InschrijvingWedstrijdId { get; set; }

        public string ZwemmerNaam { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vul een behaalde tijd in.")]
        public string BehaaldeTijd { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vul een eindplaats in.")]
        public string BehaaldePlaats { get; set; } = string.Empty;
    }
}
