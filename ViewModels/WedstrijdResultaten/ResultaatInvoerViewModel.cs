namespace Zwemclub.ViewModels.WedstrijdResultaten
{
    public class ResultaatInvoerViewModel
    {
        public int InschrijvingWedstrijdId { get; set; }

        public string ZwemmerNaam { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vul een behaalde tijd in.")]
        [RegularExpression(
            @"^(?:\d{1,3}\.\d{2}|\d+:[0-5]\d\.\d{2})$",
            ErrorMessage = "Gebruik een geldig tijdformaat, bijvoorbeeld 32.45 of 1:02.45.")]
        public string BehaaldeTijd { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vul een eindplaats in.")]
        [RegularExpression(
            @"^[1-9]\d*$",
            ErrorMessage = "De eindplaats moet een positief geheel getal zijn.")]
        public string BehaaldePlaats { get; set; } = string.Empty;
    }
}
