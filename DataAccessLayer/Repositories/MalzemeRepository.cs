using DataAccessLayer.Abstract;
using DataAccessLayer.Concreate;
using EntityLayer.Concreate;

namespace DataAccessLayer.Repositories
{
    public class MalzemeRepository : IMalzemeDal
    {
        public void Insert(Malzeme t)
        {
            using var c = new Context();
            c.Add(t);
            c.SaveChanges();
        }

        public void Delete(Malzeme t)
        {
            using var c = new Context();
            c.Remove(t);
            c.SaveChanges();
        }

        public void Update(Malzeme t)
        {
            using var c = new Context();
            c.Update(t);
            c.SaveChanges();
        }

        public List<Malzeme> GetAll()
        {
            using var c = new Context();
            return c.Malzemeler.ToList();
        }

        public Malzeme GetById(int id)
        {
            using var c = new Context();
            return c.Malzemeler.Find(id);
        }
    }
}
