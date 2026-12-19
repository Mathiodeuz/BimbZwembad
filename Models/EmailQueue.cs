namespace Zwemclub.Models
{
    public class EmailQueue
    {
        public int Id { get; set; }

        [Required]
        public string Ontvanger { get; set; } = null!;

        [Required]
        public string Onderwerp { get; set; } = null!;

        [Required]
        public string Body { get; set; } = null!;
        [Required]
        public string SjabloonNaam { get; set; } = null!;

        public DateTime AangemaaktOp { get; set; } = DateTime.UtcNow;

        public DateTime? LaatstePoging { get; set; }

        public DateTime VolgendePoging { get; set; } = DateTime.UtcNow;

        public int AantalPogingen { get; set; }

        public string? LaatsteFoutmelding { get; set; }

        public bool IsVerzonden { get; set; }
    }
}
