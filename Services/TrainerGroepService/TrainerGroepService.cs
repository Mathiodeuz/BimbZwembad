namespace Zwemclub.Services.TrainerGroepService
{
    public class TrainerGroepService(IUnitOfWork unitOfWork) : ITrainerGroepService
    {
        public async Task<IEnumerable<CustomUser>> GetBeschikbareZwemmersAsync()
        {
            return await unitOfWork.Gebruikers
                .GetActieveZwemmersZonderCoachAsync();
        }

        public async Task<IEnumerable<TrainerGroep>> GetMijnZwemmersAsync(
        string trainerId)
        {
            return await unitOfWork.TrainerGroepen
                .GetActieveZwemmersAsync(trainerId);
        }

        public async Task<CustomUser?> GetZwemmerDetailsAsync(string zwemmerId)
        {
            var zwemmer = await unitOfWork.Gebruikers
                .GetByIdAsync(zwemmerId);

            if (zwemmer == null || zwemmer.IsVerwijderd == true)
                return null;

            return zwemmer;
        }

        public async Task<IEnumerable<TrainerGroep>> GetHistoriekAsync(
        string zwemmerId)
        {
            return await unitOfWork.TrainerGroepen
                .GetHistoriekAsync(zwemmerId);
        }
        public async Task<bool> VoegZwemmerToeAsync(
        string trainerId, string zwemmerId)
        {
            var zwemmer = await unitOfWork.Gebruikers
                .GetByIdAsync(zwemmerId);

            if (zwemmer == null ||
                !zwemmer.IsActief ||
                zwemmer.IsVerwijderd == true)
                return false;

            var bestaandeKoppeling = await unitOfWork.TrainerGroepen
                .GetActieveKoppelingAsync(trainerId, zwemmerId);

            if (bestaandeKoppeling != null)
                return false;

            // Controleer of de zwemmer al een andere trainer heeft.
            var actieveZwemmers = await unitOfWork.Gebruikers
                .GetActieveZwemmersZonderCoachAsync();

            if (!actieveZwemmers.Any(z => z.Id == zwemmerId))
                return false;

            var koppeling = new TrainerGroep
            {
                TrainerId = trainerId,
                ZwemmerId = zwemmerId,
                DatumVanaf = DateOnly.FromDateTime(DateTime.Today),
                DatumTot = null
            };

            await unitOfWork.TrainerGroepen.AddAsync(koppeling);
            await unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerwijderZwemmerAsync(
        string trainerId, string zwemmerId)
        {
            var koppeling = await unitOfWork.TrainerGroepen
                .GetActieveKoppelingAsync(trainerId, zwemmerId);

            if (koppeling == null)
                return false;

            koppeling.DatumTot = DateOnly.FromDateTime(DateTime.Today);

            unitOfWork.TrainerGroepen.Update(koppeling);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ZetZwemmerInactiefAsync(
    string trainerId, string zwemmerId)
        {
            // Controleer of de zwemmer momenteel bij deze trainer hoort.
            var koppeling = await unitOfWork.TrainerGroepen
                .GetActieveKoppelingAsync(trainerId, zwemmerId);

            if (koppeling == null)
                return false;

            // Haal de zwemmer op.
            var zwemmer = await unitOfWork.Gebruikers
                .GetByIdAsync(zwemmerId);

            if (zwemmer == null || zwemmer.IsVerwijderd == true)
                return false;

            // Zet de zwemmer globaal inactief.
            zwemmer.IsActief = false;

            unitOfWork.Gebruikers.Update(zwemmer);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
        public async Task<bool> ZetZwemmerActiefAsync(
    string trainerId,
    string zwemmerId)
        {
            var koppeling = await unitOfWork.TrainerGroepen
                .GetActieveKoppelingAsync(trainerId, zwemmerId);

            if (koppeling == null)
                return false;

            var zwemmer = await unitOfWork.Gebruikers
                .GetByIdAsync(zwemmerId);

            if (zwemmer == null || zwemmer.IsVerwijderd == true)
                return false;

            if (zwemmer.IsActief)
                return false;

            zwemmer.IsActief = true;

            unitOfWork.Gebruikers.Update(zwemmer);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
