using System.ComponentModel.DataAnnotations;

namespace Zwemclub.ViewModels.AccountViewModels
{
    public class OntkoppelOuderViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Selecteer de ouder die je wilt ontkoppelen.")]
        public string OuderId { get; set; } = string.Empty;

        public List<GekoppeldeOuderItemViewModel> Ouders { get; set; } = new();

        public string? NieuwWachtwoord { get; set; }

        [Compare(nameof(NieuwWachtwoord),
            ErrorMessage = "De ingevulde wachtwoorden komen niet overeen.")]
        public string? BevestigWachtwoord { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            bool wachtwoordIngevuld =
                !string.IsNullOrWhiteSpace(NieuwWachtwoord);

            bool bevestigingIngevuld =
                !string.IsNullOrWhiteSpace(BevestigWachtwoord);

            if (wachtwoordIngevuld && !bevestigingIngevuld)
            {
                yield return new ValidationResult(
                    "Bevestig je nieuwe wachtwoord.",
                    [nameof(BevestigWachtwoord)]);
            }

            if (!wachtwoordIngevuld && bevestigingIngevuld)
            {
                yield return new ValidationResult(
                    "Vul een nieuw wachtwoord in.",
                    [nameof(NieuwWachtwoord)]);
            }
        }
    }

    public class GekoppeldeOuderItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string VolledigeNaam { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}