namespace Zwemclub.Models
{
    public class KindLeeftijdMelding
    {
        public int Id { get; set; }
        public string KindUserId { get; set; } = string.Empty;
        public string OuderUserId { get; set; } = string.Empty;
        public int MijlpaalLeeftijd { get; set; }
        public DateTime VerzondenOp { get; set; }
    }
}
