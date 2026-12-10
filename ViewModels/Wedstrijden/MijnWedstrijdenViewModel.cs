namespace Zwemclub.ViewModels.Wedstrijden
{
    public enum InschrijvingStatusType
    {
        Ingeschreven,
        Bevestigd,
        Geannuleerd
    }

    public class WedstrijdDeelnameItemViewModel
    {
        public int? InschrijvingId { get; set; }
        public int WedstrijdId { get; set; }
        public string WedstrijdNaam { get; set; } = string.Empty;
        public DateOnly Datum { get; set; }
        public DateTime DeadlineInschrijven { get; set; }
        public string? Startuur { get; set; }
        public string Reeks { get; set; } = string.Empty;
        public string Locatie { get; set; } = string.Empty;
        public string? UrlWedstrijd { get; set; }

        public string? BehaaldeTijd { get; set; }
        public string? BehaaldePlaats { get; set; }


        public InschrijvingStatusType Status { get; set; }
        public bool IsDefinitiefBevestigd { get; set; }
        public bool IsGeannuleerd { get; set; }
        public DateTime? DatumAnnulatie { get; set; }
        public string? AnnulatieReden { get; set; }
        public bool KanZelfstandigAnnuleren =>
            !IsGeannuleerd && !IsDefinitiefBevestigd && InschrijvingId.HasValue;
    }

   

    public class MijnWedstrijdenViewModel
    {
        public string ZwemmerNaam { get; set; } = string.Empty;
        public string ZwemmerEmail { get; set; } = string.Empty;
        public bool IsHardcodedVoorAccount { get; set; }
        public bool MagBevestigenEnAnnuleren { get; set; } = true;
        public List<WedstrijdDeelnameItemViewModel> AankomendeWedstrijden { get; set; } = [];
        public List<WedstrijdDeelnameItemViewModel> EerdereWedstrijden { get; set; } = [];
    }

    public class WedstrijdDetailViewModel
    {
        public int WedstrijdId { get; set; }
        public string WedstrijdNaam { get; set; } = string.Empty;
        public DateOnly Datum { get; set; }
        public DateTime DeadlineInschrijven { get; set; }
        public string? UrlWedstrijd { get; set; }
        public string PlaatsNaam { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public List<WedstrijdDeelnameItemViewModel> Reeksen { get; set; } = [];
    }

    public class AnnuleerInschrijvingViewModel
    {
        public int InschrijvingId { get; set; }
        public string WedstrijdNaam { get; set; } = string.Empty;
        public DateOnly Datum { get; set; }
        public string Reeks { get; set; } = string.Empty;
        public string Locatie { get; set; } = string.Empty;

        [Required(ErrorMessage = "Geef een annulatiereden op.")]
        [MaxLength(500, ErrorMessage = "De annulatiereden mag maximaal 500 tekens bevatten.")]
        [Display(Name = "Annulatiereden")]
        public string AnnulatieReden { get; set; } = string.Empty;
    }
}
