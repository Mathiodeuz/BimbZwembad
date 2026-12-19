using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Zwemclub.Data;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;

namespace Zwemclub.Services.KindLeeftijdMeldingService
{
    public class KindLeeftijdMeldingService(
        ZwemclubContext dbContext,
        UserManager<CustomUser> userManager,
        IEmailService emailService,
        ILogger<KindLeeftijdMeldingService> logger) : IKindLeeftijdMeldingService
    {
        public async Task VerwerkZestienJaarMeldingenAsync(CancellationToken cancellationToken = default)
        {
            var grensDatum = DateOnly.FromDateTime(DateTime.Today.AddYears(-16));

            var kandidaten = await dbContext.Users
                .Include(u => u.VoogdenAlsZwemmer)
                    .ThenInclude(v => v.Voogd)
                .Where(u => u.Geboortedatum != null
                         && u.Geboortedatum.Value <= grensDatum
                         && u.IsActief
                         && u.VoogdenAlsZwemmer.Any())
                .ToListAsync(cancellationToken);

            foreach (var kind in kandidaten)
            {
                var alVerzonden = await dbContext.KindLeeftijdMeldingen
                    .AnyAsync(m => m.KindUserId == kind.Id && m.MijlpaalLeeftijd == 16, cancellationToken);

                if (alVerzonden)
                    continue;

                var koppelingen = kind.VoogdenAlsZwemmer
                    .Where(v => !string.IsNullOrWhiteSpace(v.VoogdId))
                    .ToList();

                var minstensEenVerzonden = false;

                foreach (var koppeling in koppelingen)
                {
                    var ouder = koppeling.Voogd ?? await userManager.FindByIdAsync(koppeling.VoogdId);
                    if (ouder == null || string.IsNullOrWhiteSpace(ouder.Email))
                        continue;

                    var vervangingen = new Dictionary<string, string>
                    {
                        ["OuderNaam"] = ouder.Voornaam ?? ouder.UserName ?? "ouder",
                        ["KindNaam"] = $"{kind.Voornaam} {kind.Naam}".Trim(),
                        ["UniekNummer"] = kind.UniekNummer
                    };

                    await emailService.SendTemplateEmailAsync(
                        sjabloonNaam: "KindZestienJaar",
                        ontvanger: ouder.Email,
                        vervangingen: vervangingen);

                    dbContext.KindLeeftijdMeldingen.Add(new KindLeeftijdMelding
                    {
                        KindUserId = kind.Id,
                        OuderUserId = ouder.Id,
                        MijlpaalLeeftijd = 16,
                        VerzondenOp = DateTime.UtcNow
                    });

                    minstensEenVerzonden = true;
                    logger.LogInformation(
                        "16-jaarmelding verzonden voor kind {KindId} naar ouder {OuderId}",
                        kind.Id,
                        ouder.Id);
                }

                if (minstensEenVerzonden)
                    await dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
