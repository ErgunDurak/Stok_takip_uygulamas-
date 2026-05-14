using DataAccessLayer.Abstract;
using DataAccessLayer.Concreate;
using EntityLayer.Concreate;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class StokRepository : IStokDal
    {
        public void Insert(Stok t)
        {
            using var c = new Context();
            c.Add(t);
            c.SaveChanges();
        }

        public void Delete(Stok t)
        {
            using var c = new Context();
            c.Remove(t);
            c.SaveChanges();
        }

        public void Update(Stok t)
        {
            using var c = new Context();
            c.Update(t);
            c.SaveChanges();
        }

        public List<Stok> GetAll()
        {
            using var c = new Context();
            return c.Stoklar
                .Include(s => s.Bolum)
                .Include(s => s.Malzeme)
                .ToList();
        }

        public Stok GetById(int id)
        {
            using var c = new Context();
            return c.Stoklar
                .Include(s => s.Bolum)
                .Include(s => s.Malzeme)
                .FirstOrDefault(s => s.StokId == id);
        }

        // Belirli bir bölüme ait stokları getir
        public List<Stok> GetByBolum(int bolumId)
        {
            using var c = new Context();
            return c.Stoklar
                .Include(s => s.Malzeme)
                .Where(s => s.BolumId == bolumId)
                .ToList();
        }
    }
}
