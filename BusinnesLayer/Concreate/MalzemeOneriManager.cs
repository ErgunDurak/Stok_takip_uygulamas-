using BusinnesLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concreate;
using System.Collections.Generic;

namespace BusinnesLayer.Concreate
{
    public class MalzemeOneriManager : IMalzemeOneriService
    {
        private readonly IMalzemeOneriDal _malzemeOneriDal;

        public MalzemeOneriManager(IMalzemeOneriDal malzemeOneriDal)
        {
            _malzemeOneriDal = malzemeOneriDal;
        }

        public void TAdd(MalzemeOneri t)
        {
            _malzemeOneriDal.Insert(t);
        }

        public void TDelete(MalzemeOneri t)
        {
            _malzemeOneriDal.Delete(t);
        }

        public MalzemeOneri TGetById(int id)
        {
            return _malzemeOneriDal.GetById(id);
        }

        public List<MalzemeOneri> TGetList()
        {
            return _malzemeOneriDal.GetAll();
        }

        public void TUpdate(MalzemeOneri t)
        {
            _malzemeOneriDal.Update(t);
        }
    }
}
