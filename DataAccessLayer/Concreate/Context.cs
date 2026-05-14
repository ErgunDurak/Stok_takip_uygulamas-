using Microsoft.EntityFrameworkCore;
using EntityLayer.Concreate;

namespace DataAccessLayer.Concreate
{
    public class Context : Microsoft.EntityFrameworkCore.DbContext
    {
        protected override void OnConfiguring(Microsoft.EntityFrameworkCore.DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-OJACJUR\\SQLEXPRESS;database=AmbarDb;integrated security=true;");
        }

        public DbSet<Bolum> Bolumler { get; set; }
        public DbSet<Malzeme> Malzemeler { get; set; }
        public DbSet<Stok> Stoklar { get; set; }
        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<MalzemeOneri> MalzemeOnerileri { get; set; }
    }
}

