using System.ComponentModel.DataAnnotations;

namespace Zwemclub.ViewModels
{
    public class GekoppeldKindItemViewModel
    {
        public string KindId { get; set; } = string.Empty;
        public string VolledigeNaam { get; set; } = string.Empty;
        public string UniekNummer { get; set; } = string.Empty;
        public DateOnly? Geboortedatum { get; set; }
        public bool IsKind { get; set; }
    }

    public class KinderenBeheerViewModel
    {
        public string OuderNaam { get; set; } = string.Empty;
        public List<GekoppeldKindItemViewModel> Kinderen { get; set; } = [];
    }

    public class NieuwKindViewModel
    {
        [Required(ErrorMessage = "Voornaam is verplicht.")]
        [MaxLength(100)]
        public string Voornaam { get; set; } = string.Empty;

        [Required(ErrorMessage = "Achternaam is verplicht.")]
        [MaxLength(100)]
        public string Naam { get; set; } = string.Empty;

        [Required(ErrorMessage = "Geboortedatum is verplicht.")]
        [DataType(DataType.Date)]
        public DateOnly? Geboortedatum { get; set; }

        [Display(Name = "Geslacht")]
        [Required(ErrorMessage = "Geslacht is verplicht.")]
        public int? GeslachtId { get; set; }
    }
}