using Microsoft.AspNetCore.Mvc.Rendering;

namespace Zwemclub.ViewModels.Gebruiker
{
    public class GebruikerBeheerDetailViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string? Voornaam { get; set; }

        [Required]
        [MaxLength(256)]
        public string? Naam { get; set; }

        public DateOnly? Geboortedatum { get; set; }

        public int? GeslachtId { get; set; }

        public IEnumerable<SelectListItem> Geslachten { get; set; }
            = [];

        public string? UniekNummer { get; set; }

        [MaxLength(256)]
        public string? FederatieNummer { get; set; }

        public string? Telefoonnummer { get; set; }

        [Required]
        public string Rol { get; set; } = string.Empty;

        public bool IsActief { get; set; }
        public string HuidigeRol { get; set; } = string.Empty;
        public bool CanUsePictures { get; set; }
    }
}
