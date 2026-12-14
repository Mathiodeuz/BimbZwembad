using Microsoft.EntityFrameworkCore;
using Zwemclub.Data;
using Zwemclub.Models;
using Zwemclub.ViewModels.Wedstrijden;

namespace Zwemclub.Data.Repository
{
    public class InschrijvingWedstrijdRepository(ZwemclubContext context)
        : GenericRepository<InschrijvingWedstrijd>(context), IInschrijvingWedstrijdRepository
    {
        public async Task<IEnumerable<InschrijvingWedstrijd>> GetByZwemmerAsync(string zwemmerId)
        {
            return await context.InschrijvingWedstrijden
                .Include(i => i.WedstrijdReeks)
                .Where(i => i.ZwemmerId == zwemmerId && !i.IsVerwijderd)
                .ToListAsync();
        }

        public async Task<IEnumerable<InschrijvingWedstrijd>> GetByWedstrijdReeksAsync(int wedstrijdReeksId)
        {
            return await context.InschrijvingWedstrijden
                .Include(i => i.Zwemmer)
                .Where(i => i.WedstrijdReeksId == wedstrijdReeksId && !i.IsVerwijderd)
                .ToListAsync();
        }

        public async Task<IEnumerable<InschrijvingWedstrijd>> GetDefinitieveByWedstrijdAsync(int wedstrijdId)
        {
            return await context.InschrijvingWedstrijden
                .Include(i => i.Zwemmer)
                .Include(i => i.WedstrijdReeks)
                .Where(i => i.WedstrijdReeks.WedstrijdId == wedstrijdId
                         && i.DatumDefinitief != null
                         && i.DatumAnnulatie == null
                         && !i.IsVerwijderd)
                .ToListAsync();
        }

        public async Task<bool> BestaatAsync(string zwemmerId, int wedstrijdReeksId)
        {
            return await context.InschrijvingWedstrijden
                .AnyAsync(i => i.ZwemmerId == zwemmerId
                            && i.WedstrijdReeksId == wedstrijdReeksId
                            && i.DatumAnnulatie == null
                            && !i.IsVerwijderd);
        }

        /*public async Task<List<WedstrijdDeelnameItemViewModel>>
    GetWedstrijdenVoorZwemmerAsync(string zwemmerId)
        {
            return await context.InschrijvingWedstrijden
                .AsNoTracking()
                .Where(i =>
                    i.ZwemmerId == zwemmerId &&
                    !i.IsVerwijderd &&
                    !i.WedstrijdReeks.IsVerwijderd &&
                    !i.WedstrijdReeks.Wedstrijd.IsVerwijderd)
                .Select(i => new WedstrijdDeelnameItemViewModel
                {
                    InschrijvingId = i.Id,

                    WedstrijdId = i.WedstrijdReeks.Wedstrijd.Id,
                    WedstrijdNaam = i.WedstrijdReeks.Wedstrijd.Naam,
                    Datum = i.WedstrijdReeks.Wedstrijd.Datum,
                    DeadlineInschrijven =
                        i.WedstrijdReeks.Wedstrijd.DeadlineInschrijven,

                    Startuur = i.WedstrijdReeks.Startuur,

                    Reeks = i.WedstrijdReeks.ReeksType.Naam,

                    Locatie = i.WedstrijdReeks.Wedstrijd.Plaats.Naam,

                    BehaaldeTijd = i.BehaaldeTijd,
                    BehaaldePlaats = i.BehaaldePlaats,

                    IsGeannuleerd = i.DatumAnnulatie != null,
                    IsDefinitiefBevestigd = i.DatumDefinitief != null,

                    DatumAnnulatie = i.DatumAnnulatie,
                    AnnulatieReden = i.RedenAnnulatie,

                    Status = i.DatumAnnulatie != null
                        ? InschrijvingStatusType.Geannuleerd
                        : i.DatumDefinitief != null
                            ? InschrijvingStatusType.Bevestigd
                            : InschrijvingStatusType.Ingeschreven
                })
                .ToListAsync();
        }*/

        public async Task<IEnumerable<InschrijvingWedstrijd>> GetByTrainerAsync(string trainerId)
        {
            return await context.InschrijvingWedstrijden
            .Include(i => i.Zwemmer)
            .Include(i => i.WedstrijdReeks)
            .ThenInclude(r => r.Wedstrijd)
            .Include(i => i.WedstrijdReeks)
            .ThenInclude(r => r.ReeksType)
            .Where(i => i.TrainerId == trainerId && !i.IsVerwijderd)
            .OrderByDescending(i => i.DatumInschrijving)
            .ToListAsync();
        }

        public async Task<IEnumerable<InschrijvingWedstrijd>>
    GetDefinitieveByReeksEnTrainerAsync(
        int wedstrijdReeksId,
        string trainerId)
        {
            return await context.InschrijvingWedstrijden
                .Include(i => i.Zwemmer)
                .Include(i => i.WedstrijdReeks)
                    .ThenInclude(r => r.Wedstrijd)
                .Include(i => i.WedstrijdReeks)
                    .ThenInclude(r => r.ReeksType)
                .Where(i =>
                    i.WedstrijdReeksId == wedstrijdReeksId &&
                    i.TrainerId == trainerId &&
                    i.DatumDefinitief != null &&
                    i.DatumAnnulatie == null &&
                    !i.IsVerwijderd)
                .OrderBy(i => i.Zwemmer.Naam)
                .ThenBy(i => i.Zwemmer.Voornaam)
                .ToListAsync();
        }

        public async Task<IEnumerable<InschrijvingWedstrijd>> GetWedstrijdenVoorZwemmerAsync(string zwemmerId)
        {
            return await context.InschrijvingWedstrijden
        .AsNoTracking()
        .Where(i =>
            i.ZwemmerId == zwemmerId &&
            !i.IsVerwijderd &&
            !i.WedstrijdReeks.IsVerwijderd &&
            !i.WedstrijdReeks.Wedstrijd.IsVerwijderd)
        .Include(i => i.WedstrijdReeks)
            .ThenInclude(r => r.Wedstrijd)
                .ThenInclude(w => w.Plaats)
        .Include(i => i.WedstrijdReeks)
            .ThenInclude(r => r.ReeksType)
        .OrderBy(i => i.WedstrijdReeks.Wedstrijd.Datum)
        .ToListAsync();
        }
    }
}
