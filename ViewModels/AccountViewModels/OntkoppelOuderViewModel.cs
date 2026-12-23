using System.ComponentModel.DataAnnotations;

namespace Zwemclub.ViewModels.AccountViewModels
{
    public class OntkoppelOuderViewModel : IValidatableObject
    {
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
}