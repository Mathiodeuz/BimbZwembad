namespace Zwemclub.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vul je e-mailadres of uniek nummer in.")]
        [Display(Name = "E-mailadres of uniek nummer")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Wachtwoord is verplicht.")]
        [DataType(DataType.Password)]
        public string Wachtwoord { get; set; } = string.Empty;
    }
}
