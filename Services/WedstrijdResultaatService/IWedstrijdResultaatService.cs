using Zwemclub.ViewModels.WedstrijdResultaten;

namespace Zwemclub.Services.WedstrijdResultaatService
{
    public interface IWedstrijdResultaatService
    {
        Task<List<Wedstrijd>> GetAfgelopenWedstrijdenAsync();

        Task<List<WedstrijdReeks>> GetReeksenAsync(
            int wedstrijdId);

        Task<WedstrijdResultatenViewModel> GetResultatenInvoerAsync(
            int wedstrijdReeksId,
            string trainerId);

        Task OpslaanResultatenAsync(
            WedstrijdResultatenViewModel model,
            string trainerId);
    }
}
