using Zwemclub.ViewModels;

namespace Zwemclub.Data.Repository
{
    public interface IInschrijvingWedstrijdRepository:IGenericRepository<InschrijvingWedstrijd>
    {
        Task<IEnumerable<InschrijvingWedstrijd>> GetByZwemmerAsync(string zwemmerId);
        Task<IEnumerable<InschrijvingWedstrijd>> GetByWedstrijdReeksAsync(int wedstrijdReeksId);
        Task<IEnumerable<InschrijvingWedstrijd>> GetDefinitieveByWedstrijdAsync(int wedstrijdId);
        Task<List<WedstrijdDeelnameItemViewModel>> GetWedstrijdenVoorZwemmerAsync(string zwemmerId);
        Task<bool> BestaatAsync(string zwemmerId, int wedstrijdReeksId);
        Task<IEnumerable<InschrijvingWedstrijd>> GetByTrainerAsync(string trainerId);
        Task<IEnumerable<InschrijvingWedstrijd>>GetDefinitieveByReeksEnTrainerAsync(int wedstrijdReeksId,string trainerId);
    }


}
