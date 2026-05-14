using DataAccessLayer.Abstract;
using DataAccessLayer.Concreate;
using EntityLayer.Concreate;

namespace DataAccessLayer.Repositories
{
    public class EfAdminRepository : GenericRepository<Admin>, IAdminDal
    {
    }
}
