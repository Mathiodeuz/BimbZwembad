using System.Text.Json.Serialization;

namespace Zwemclub.ViewModels.AccountViewModels
{
    public class RegistratieViewModel : IValidatableObject
    {
        [Required]
        public string Rol { get; set; } = string.Empty;

        [Required(ErrorMessage = "Voornaam is verplicht.")]
        [MaxLength(256)]
        public string Voornaam { get; set; } = string.Empty;

        [Required(ErrorMessage = "Achternaam is verplicht.")]
        [MaxLength(256)]
        public string Naam { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Ongeldig e-mailadres.")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Ongeldig telefoonnummer.")]
        public string? Telefoon { get; set; }

        public DateOnly? Geboortedatum { get; set; }

        [Required(ErrorMessage = "Selecteer je geslacht.")]
        public int? GeslachtId { get; set; }

        [Required(ErrorMessage = "Wachtwoord is verplicht.")]
        [DataType(DataType.Password)]
        public string Wachtwoord { get; set; } = string.Empty;

        [Compare(nameof(Wachtwoord), ErrorMessage = "De wachtwoorden komen niet overeen.")]
        [DataType(DataType.Password)]
        public string BevestigWachtwoord { get; set; } = string.Empty;

        [JsonIgnore]
        public IFormFile? ProfielFoto { get; set; }

        public string? ProfielFotoPad { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var isKind = string.Equals(Rol, "Kind", StringComparison.OrdinalIgnoreCase);
            var isZwemmerOfKind = isKind || string.Equals(Rol, "Zwemmer", StringComparison.OrdinalIgnoreCase);

            if (!isKind && string.IsNullOrWhiteSpace(Email))
            {
                yield return new ValidationResult(
                    "E-mailadres is verplicht.",
                    [nameof(Email)]);
            }

            if (isZwemmerOfKind && Geboortedatum is null)
            {
                yield return new ValidationResult(
                    "Geboortedatum is verplicht.",
                    [nameof(Geboortedatum)]);
            }
        }
    }
}
