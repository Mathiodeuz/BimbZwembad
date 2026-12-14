namespace Zwemclub.ViewModels.VoorzitterWedstrijdViewModels
{
    public class WedstrijdAanmakenViewModel:IValidatableObject
    {
        [Required(ErrorMessage = "De naam van de wedstrijd is verplicht.")]
        [MaxLength(256)]
        public string Naam { get; set; } = string.Empty;

        [Required(ErrorMessage = "De datum van de wedstrijd is verplicht.")]
        public DateOnly? Datum { get; set; }

        [Required(ErrorMessage = "De inschrijvingsdeadline is verplicht.")]
        public DateTime? DeadlineInschrijven { get; set; }

        [Url(ErrorMessage = "Geef een geldige URL in.")]
        [MaxLength(2000)]
        public string? UrlWedstrijd { get; set; }


        // Locatiegegevens

        [Required(ErrorMessage = "De naam van de locatie is verplicht.")]
        [MaxLength(256)]
        public string PlaatsNaam { get; set; } = string.Empty;

        [Required(ErrorMessage = "De straat is verplicht.")]
        [MaxLength(256)]
        public string Straat { get; set; } = string.Empty;

        [Required(ErrorMessage = "Het huisnummer is verplicht.")]
        [MaxLength(256)]
        public string HuisNummer { get; set; } = string.Empty;

        [Required(ErrorMessage = "De postcode is verplicht.")]
        [MaxLength(256)]
        public string Postcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "De gemeente is verplicht.")]
        [MaxLength(256)]
        public string Gemeente { get; set; } = string.Empty;

        [MaxLength(256)]
        public string? Land { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Datum.HasValue && DeadlineInschrijven.HasValue)
            {
                var deadlineDatum = DateOnly.FromDateTime(DeadlineInschrijven.Value);

                if (deadlineDatum > Datum.Value)
                {
                    yield return new ValidationResult(
                        "De deadline voor inschrijvingen mag niet na de wedstrijddatum liggen.",
                        [nameof(DeadlineInschrijven)]
                    );
                }
            }
        }
    }


}
