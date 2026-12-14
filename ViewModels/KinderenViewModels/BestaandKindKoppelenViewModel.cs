using System.ComponentModel.DataAnnotations;

namespace Zwemclub.ViewModels.KinderenViewModels
{
    public class BestaandKindKoppelenViewModel
    {
        [Required(ErrorMessage = "Vul het unieke nummer van het kind in.")]
        [Display(Name = "Uniek nummer")]
        public string UniekNummer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vul de geboortedatum van het kind in.")]
        [DataType(DataType.Date)]
        [Display(Name = "Geboortedatum")]
        public DateOnly? Geboortedatum { get; set; }
    }
}