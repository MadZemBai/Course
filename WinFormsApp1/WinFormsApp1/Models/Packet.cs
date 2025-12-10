namespace WinFormsApp1.Models
{
    public class Packet
    {
        public int IDPacket { get; set; } // ✅ Primary Key
        public string Atauy { get; set; }
        public bool Planshet { get; set; }
        public bool English { get; set; }
        public bool Psycholog { get; set; }
        public decimal? Stipendia { get; set; }
        public bool Vypusknoi { get; set; }
        public decimal Bagasy { get; set; }
    }
}