using Microsoft.EntityFrameworkCore;
using Zwemclub.Data;
using Zwemclub.Models;
using Zwemclub.ViewModels;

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

        public async Task<List<WedstrijdDeelnameItemViewModel>> GetWedstrijdenVoorZwemmerAsync(string zwemmerId)
        {
            return await (
                from i in context.InschrijvingWedstrijden.AsNoTracking()
                join wr in context.WedstrijdReeksen.AsNoTracking()
                    on i.WedstrijdReeksId equals wr.Id
                join w in context.Wedstrijden.AsNoTracking()
                    on wr.WedstrijdId equals w.Id
                join rt in context.ReeksTypes.AsNoTracking()
                    on wr.ReeksTypeId equals rt.Id
                join p in context.Plaatsen.AsNoTracking()
                    on w.PlaatsId equals p.Id
                where i.ZwemmerId == zwemmerId && !i.IsVerwijderd
                select new WedstrijdDeelnameItemViewModel
                {
                    InschrijvingId = i.Id,
                    WedstrijdId = w.Id,
                    WedstrijdNaam = w.Naam,
                    Datum = w.Datum,
                    DeadlineInschrijven = w.DeadlineInschrijven,
                    Startuur = wr.Startuur,
                    Reeks = rt.Naam,
                    Locatie = $"{p.Naam} ({p.Gemeente})",
                    UrlWedstrijd = w.UrlWedstrijd,
                    IsDefinitiefBevestigd = i.DatumDefinitief != null,
                    IsGeannuleerd = i.DatumAnnulatie != null,
                    DatumAnnulatie = i.DatumAnnulatie,
                    AnnulatieReden = i.RedenAnnulatie,
                    Status = i.DatumAnnulatie != null
                        ? InschrijvingStatusType.Geannuleerd
                        : (i.DatumDefinitief != null
                            ? InschrijvingStatusType.Bevestigd
                            : InschrijvingStatusType.Ingeschreven)
                }).ToListAsync();
        }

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
    }
}
