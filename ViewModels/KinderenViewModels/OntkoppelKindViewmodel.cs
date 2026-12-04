using System.ComponentModel.DataAnnotations;

namespace Zwemclub.ViewModels.KinderenViewModels
{
    public class OntkoppelKindViewModel
    {
        [Required]
        public string KindId { get; set; } = string.Empty;

        public string VolledigeNaam { get; set; } = string.Empty;
        public string UniekNummer { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefoonnummer { get; set; }
        public bool BevestigOntkoppelen { get; set; }
    }
}