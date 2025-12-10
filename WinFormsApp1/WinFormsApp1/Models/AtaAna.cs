namespace WinFormsApp1.Models
{
    public class AtaAna
    {
        public int IDAtaAna { get; set; } // ✅ Primary Key
        public string Esimi { get; set; }
        public string TelefonNomer { get; set; }
        public int IDStudent { get; set; }
    }
}