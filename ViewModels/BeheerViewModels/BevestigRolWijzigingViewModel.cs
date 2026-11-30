namespace Zwemclub.ViewModels.BeheerViewModels
{
    public class BevestigRolWijzigingViewModel
    {
        public string GebruikerId { get; set; } = string.Empty;

        public string? Voornaam { get; set; }

        public string? Naam { get; set; }

        public string? Email { get; set; }

        public DateOnly? Geboortedatum { get; set; }

        public int? GeslachtId { get; set; }

        public string? FederatieNummer { get; set; }

        public string? Telefoonnummer { get; set; }

        public bool IsActief { get; set; }

        public string HuidigeRol { get; set; } = string.Empty;

        [Required]
        public string NieuweRol { get; set; } = string.Empty;
    }
}
