using BusinnesLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concreate;
using System.Collections.Generic;
using System.Linq;

namespace BusinnesLayer.Concreate
{
    public class AdminManager : GenericManager<Admin>, IAdminService
    {
        private readonly IAdminDal _adminDal;

        public AdminManager(IAdminDal adminDal) : base(adminDal)
        {
            _adminDal = adminDal;
        }

        public override void TAdd(Admin t)
        {
            if (string.IsNullOrWhiteSpace(t.UserName))
                throw new ArgumentException("Kullanıcı adı boş geçilemez.");

            if (t.UserName.Length > 50)
                throw new ArgumentException("Kullanıcı adı en fazla 50 karakter olabilir.");

            if (string.IsNullOrWhiteSpace(t.Password))
                throw new ArgumentException("Şifre boş geçilemez.");

            if (t.Password.Length > 50)
                throw new ArgumentException("Şifre en fazla 50 karakter olabilir.");

            base.TAdd(t);
        }

        public override void TUpdate(Admin t)
        {
            if (string.IsNullOrWhiteSpace(t.UserName))
                throw new ArgumentException("Kullanıcı adı boş geçilemez.");

            if (t.UserName.Length > 50)
                throw new ArgumentException("Kullanıcı adı en fazla 50 karakter olabilir.");

            if (string.IsNullOrWhiteSpace(t.Password))
                throw new ArgumentException("Şifre boş geçilemez.");

            if (t.Password.Length > 50)
                throw new ArgumentException("Şifre en fazla 50 karakter olabilir.");

            base.TUpdate(t);
        }

        public Admin Login(string userName, string password)
        {
            return _adminDal.GetAll().FirstOrDefault(x => x.UserName == userName && x.Password == password);
        }
    }
}
