namespace WinFormsApp1.Models
{
    public class Student
    {
        public int IDStudent { get; set; }
        public string Esimi { get; set; }
        public string Tegi { get; set; }
        public string Pancombinatsiyasy { get; set; }
        public string Synyby { get; set; } // Nullable емес, бірақ SQL-да рұқсат бар
        public string Mekenzhai { get; set; }
        public string NomerTelefon { get; set; }
        public int IDPacket { get; set; }
        public int IDCurator { get; set; }
    }
}