using DataAccessLayer.Abstract;
using DataAccessLayer.Concreate;
using EntityLayer.Concreate;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class BolumRepository : IBolumDal
    {
        public void Insert(Bolum t)
        {
            using var c = new Context();
            c.Add(t);
            c.SaveChanges();
        }

        public void Delete(Bolum t)
        {
            using var c = new Context();
            c.Remove(t);
            c.SaveChanges();
        }

        public void Update(Bolum t)
        {
            using var c = new Context();
            c.Update(t);
            c.SaveChanges();
        }

        public List<Bolum> GetAll()
        {
            using var c = new Context();
            return c.Bolumler.ToList();
        }

        public Bolum GetById(int id)
        {
            using var c = new Context();
            return c.Bolumler.Find(id);
        }
    }
}
