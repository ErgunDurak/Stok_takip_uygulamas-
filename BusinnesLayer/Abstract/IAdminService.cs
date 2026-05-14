using EntityLayer.Concreate;
using System.Collections.Generic;

namespace BusinnesLayer.Abstract
{
    public interface IAdminService : IGenericService<Admin>
    {
        Admin Login(string userName, string password);
    }
}
