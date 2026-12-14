using Zwemclub.ViewModels.Wedstrijden;

namespace Zwemclub.Services.WedstrijdService
{
    public interface IWedstrijdService
    {
        Task<List<WedstrijdDeelnameItemViewModel>>
            GetWedstrijdenVoorZwemmerAsync(string zwemmerId);
    }
}
