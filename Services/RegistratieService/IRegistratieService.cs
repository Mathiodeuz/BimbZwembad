using Zwemclub.ViewModels.AccountViewModels;

namespace Zwemclub.Services.RegistratieService
{
    public interface IRegistratieService
    {
        Task<IdentityResult> RegistreerAsync(RegistratieViewModel model);
    }
}
