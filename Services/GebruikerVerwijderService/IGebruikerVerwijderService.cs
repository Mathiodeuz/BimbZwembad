namespace Zwemclub.Services.GebruikerVerwijderService
{
    public interface IGebruikerVerwijderService
    {
        Task<IdentityResult> VerwijderGebruikerAsync(CustomUser user);
    }
}
