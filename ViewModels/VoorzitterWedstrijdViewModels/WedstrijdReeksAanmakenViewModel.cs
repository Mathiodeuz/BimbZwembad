using Microsoft.AspNetCore.Mvc.Rendering;

namespace Zwemclub.ViewModels.VoorzitterWedstrijdViewModels
{
    public class WedstrijdReeksAanmakenViewModel
    {
        public int WedstrijdId { get; set; }

        public int Id { get; set; }

        [Required(ErrorMessage = "Selecteer een reekstype.")]
        public int? ReeksTypeId { get; set; }

        [Required(ErrorMessage = "Selecteer een geslacht.")]
        public int? GeslachtId { get; set; }

        [Required(ErrorMessage = "Het startuur is verplicht.")]
        [RegularExpression(
            @"^([01]\d|2[0-3]):[0-5]\d$",
            ErrorMessage = "Geef een geldig startuur op."
        )]
        public string Startuur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Het maximale aantal inschrijvingen is verplicht.")]
        [Range(1, int.MaxValue, ErrorMessage = "Het maximale aantal inschrijvingen moet groter zijn dan 0.")]
        public int? MaxAantalInschrijvingen { get; set; }

        public IEnumerable<SelectListItem> ReeksTypes { get; set; } = [];

        public IEnumerable<SelectListItem> Geslachten { get; set; } = [];
    }
}
