using System.ComponentModel.DataAnnotations;

namespace Zwemclub.ViewModels.AccountViewModels
{
    public class WachtwoordInstellenViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vul een nieuw wachtwoord in.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nieuw wachtwoord")]
        public string NieuwWachtwoord { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bevestig je nieuwe wachtwoord.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NieuwWachtwoord), ErrorMessage = "De wachtwoorden komen niet overeen.")]
        [Display(Name = "Bevestig wachtwoord")]
        public string BevestigWachtwoord { get; set; } = string.Empty;
    }
}