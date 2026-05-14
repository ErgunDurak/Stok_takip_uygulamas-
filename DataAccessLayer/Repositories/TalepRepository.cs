using DataAccessLayer.Abstract;
using DataAccessLayer.Concreate;
using EntityLayer.Concreate;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class TalepRepository : ITalepDal
    {
        public void Insert(Talep t)
        {
            using var c = new Context();
            c.Add(t);
            c.SaveChanges();
        }

        public void Delete(Talep t)
        {
            using var c = new Context();
            c.Remove(t);
            c.SaveChanges();
        }

        public void Update(Talep t)
        {
            using var c = new Context();
            c.Update(t);
            c.SaveChanges();
        }

        public List<Talep> GetAll()
        {
            using var c = new Context();
            return c.Talepler
                .Include(t => t.Bolum)
                .Include(t => t.Malzeme)
                .ToList();
        }

        public Talep GetById(int id)
        {
            using var c = new Context();
            return c.Talepler
                .Include(t => t.Bolum)
                .Include(t => t.Malzeme)
                .FirstOrDefault(t => t.TalepId == id);
        }

        // Belirli bir bölüme ait talepleri getir
        public List<Talep> GetByBolum(int bolumId)
        {
            using var c = new Context();
            return c.Talepler
                .Include(t => t.Malzeme)
                .Where(t => t.BolumId == bolumId)
                .ToList();
        }
    }
}
