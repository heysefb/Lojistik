using Microsoft.EntityFrameworkCore;
using LojistikTakip.EntityLayer.Concrete; // <--- İŞTE EN ÖNEMLİ, EKSİK OLAN PARÇA BU!
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;

namespace LojistikTakip.DataAccessLayer.Concrete
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Senin verdiğin şifreli bağlantı adresi:
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=LojistikDb;User Id=sa;Password=Guc1uB!rSifre123;TrustServerCertificate=True");
        }

        public DbSet<Arac> Aracs { get; set; }
        public DbSet<Musteri> Musteris { get; set; }
        public DbSet<Sofor> Sofors { get; set; }
        public DbSet<Tasima> Tasimas { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Bildirim> Bildirims { get; set; }
    }
}