namespace Zwemclub.ViewModels.Gebruiker
{
    public class GebruikerBeheerOverzichtViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string Voornaam { get; set; } = string.Empty;

        public string Naam { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string UniekNummer { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public bool IsActief { get; set; }
        public bool CanUsePictures { get; set; }
    }
}
