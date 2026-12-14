namespace Zwemclub.ViewModels.Trainer
{
    public class TrainerInschrijvingItemViewModel
    {
        public int Id { get; set; }

        public string ZwemmerNaam { get; set; } = string.Empty;

        public string WedstrijdNaam { get; set; } = string.Empty;

        public string ReeksNaam { get; set; } = string.Empty;

        public DateOnly WedstrijdDatum { get; set; }

        public string Startuur { get; set; } = string.Empty;

        public DateTime DatumInschrijving { get; set; }

        public DateTime? DatumDefinitief { get; set; }

        public DateTime? DatumAnnulatie { get; set; }

        public string? RedenAnnulatie { get; set; }

        public bool IsDefinitief => DatumDefinitief != null;

        public bool IsGeannuleerd => DatumAnnulatie != null;
    }
}
