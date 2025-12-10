using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Student { get; set; }
        public DbSet<AtaAna> AtaAna { get; set; }
        public DbSet<Packet> Packet { get; set; }
        public DbSet<Curator> Curator { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-FI59OOT\SQLEXPRESS;Database=Course;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasKey(s => s.IDStudent);
            modelBuilder.Entity<AtaAna>().HasKey(a => a.IDAtaAna);
            modelBuilder.Entity<Packet>().HasKey(p => p.IDPacket);
            modelBuilder.Entity<Curator>().HasKey(c => c.IDCurator);

            modelBuilder.Entity<Student>().ToTable("Student");
            modelBuilder.Entity<AtaAna>().ToTable("AtaAna");
            modelBuilder.Entity<Packet>().ToTable("Packet");
            modelBuilder.Entity<Curator>().ToTable("Curator");
        }
    }
}