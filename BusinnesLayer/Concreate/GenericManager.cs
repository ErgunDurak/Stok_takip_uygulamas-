using BusinnesLayer.Abstract;
using DataAccessLayer.Abstract;
using System.Collections.Generic;

namespace BusinnesLayer.Concreate
{
    public class GenericManager<T> : IGenericService<T> where T : class
    {
        private readonly IGenericDal<T> _genericDal;

        public GenericManager(IGenericDal<T> genericDal)
        {
            _genericDal = genericDal;
        }

        public virtual void TAdd(T t) => _genericDal.Insert(t);

        public virtual void TDelete(T t) => _genericDal.Delete(t);

        public virtual void TUpdate(T t) => _genericDal.Update(t);

        public virtual List<T> TGetList() => _genericDal.GetAll();

        public virtual T TGetById(int id) => _genericDal.GetById(id);
    }
}
