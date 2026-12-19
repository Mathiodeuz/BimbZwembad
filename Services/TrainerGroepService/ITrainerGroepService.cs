namespace Zwemclub.Services.TrainerGroepService
{
    public interface ITrainerGroepService
    {
        Task<IEnumerable<CustomUser>> GetBeschikbareZwemmersAsync();

        Task<IEnumerable<TrainerGroep>> GetMijnZwemmersAsync(
            string trainerId);

        Task<CustomUser?> GetZwemmerDetailsAsync(string zwemmerId);

        Task<IEnumerable<TrainerGroep>> GetHistoriekAsync(
            string zwemmerId);

        Task<bool> VoegZwemmerToeAsync(
            string trainerId, string zwemmerId);

        Task<bool> VerwijderZwemmerAsync(
            string trainerId, string zwemmerId);

        Task<bool> ZetZwemmerInactiefAsync(
    string trainerId,
    string zwemmerId);

        Task<bool> ZetZwemmerActiefAsync(string trainerId, string zwemmerId);
    }
}
