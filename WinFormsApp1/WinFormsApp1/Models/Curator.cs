namespace WinFormsApp1.Models
{
    public class Curator
    {
        public int IDCurator { get; set; } // ✅ Primary Key
        public string Esimi { get; set; }
        public string Pancombinatsiyasy { get; set; }
        public bool Mentor { get; set; }
        public bool Kosymsha { get; set; }
        public bool Vebinar { get; set; }
    }
}