namespace Zwemclub.ViewModels.Gebruiker
{
    public class BevestigRolWijzigingViewModel
    {
        public string GebruikerId { get; set; } = string.Empty;

        public string? Voornaam { get; set; }

        public string? Naam { get; set; }

        public string HuidigeRol { get; set; } = string.Empty;
        public string? Email { get; set; }

        [Required]
        public string NieuweRol { get; set; } = string.Empty;
    }
}
