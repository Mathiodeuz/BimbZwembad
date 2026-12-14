using Zwemclub.ViewModels.Wedstrijden;

namespace Zwemclub.Services.WedstrijdService
{
    public class WedstrijdService(IUnitOfWork unitOfWork) : IWedstrijdService
    {
        public async Task<List<WedstrijdDeelnameItemViewModel>>
    GetWedstrijdenVoorZwemmerAsync(string zwemmerId)
        {
            var inschrijvingen = await unitOfWork.InschrijvingWedstrijden
                .GetWedstrijdenVoorZwemmerAsync(zwemmerId);

            return inschrijvingen.Select(i =>
                new WedstrijdDeelnameItemViewModel
                {
                    InschrijvingId = i.Id,

                    WedstrijdId = i.WedstrijdReeks.Wedstrijd.Id,
                    WedstrijdNaam = i.WedstrijdReeks.Wedstrijd.Naam,
                    Datum = i.WedstrijdReeks.Wedstrijd.Datum,

                    DeadlineInschrijven = i.WedstrijdReeks.Wedstrijd.DeadlineInschrijven,
                    Startuur = i.WedstrijdReeks.Startuur,

                    Reeks = i.WedstrijdReeks.ReeksType.Naam,
                    Locatie = i.WedstrijdReeks.Wedstrijd.Plaats.Naam,

                    UrlWedstrijd = i.WedstrijdReeks.Wedstrijd.UrlWedstrijd,

                    BehaaldeTijd = i.BehaaldeTijd,
                    BehaaldePlaats = i.BehaaldePlaats,

                    IsGeannuleerd = i.DatumAnnulatie.HasValue,
                    IsDefinitiefBevestigd = i.DatumDefinitief.HasValue,

                    DatumAnnulatie = i.DatumAnnulatie,
                    AnnulatieReden = i.RedenAnnulatie,

                    Status = i.DatumAnnulatie.HasValue
                        ? InschrijvingStatusType.Geannuleerd
                        : i.DatumDefinitief.HasValue
                            ? InschrijvingStatusType.Bevestigd
                            : InschrijvingStatusType.Ingeschreven
                })
                .ToList();
        }
    }
}
