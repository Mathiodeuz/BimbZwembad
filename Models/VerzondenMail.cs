namespace Zwemclub.Models
{
    public class VerzondenMail
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(256)]
        public string Onderwerp { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Body { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string Ontvanger { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string SjabloonNaam { get; set; } = string.Empty;

        public DateTime VerzendDatum { get; set; }
    }
}
