using BusinnesLayer.Abstract;
using DataAccessLayer.Repositories;
using EntityLayer.Concreate;

using DataAccessLayer.Abstract;

namespace BusinnesLayer.Concreate
{
    public class MalzemeManager : GenericManager<Malzeme>, IMalzemeService
    {
        private readonly IMalzemeDal _malzemeDal;

        public MalzemeManager(IMalzemeDal malzemeDal) : base(malzemeDal)
        {
            _malzemeDal = malzemeDal;
        }

        public override void TAdd(Malzeme t)
        {
            if (string.IsNullOrWhiteSpace(t.MalzemeAdi))
                throw new ArgumentException("Malzeme ismi boş geçilemez.");

            if (t.MalzemeAdi.Length > 150)
                throw new ArgumentException("Malzeme ismi en fazla 150 karakter olabilir.");

            if (!string.IsNullOrEmpty(t.Birim) && t.Birim.Length > 50)
                throw new ArgumentException("Birim en fazla 50 karakter olabilir.");

            base.TAdd(t);
        }

        public override void TUpdate(Malzeme t)
        {
            if (string.IsNullOrWhiteSpace(t.MalzemeAdi))
                throw new ArgumentException("Malzeme ismi boş geçilemez.");

            if (t.MalzemeAdi.Length > 150)
                throw new ArgumentException("Malzeme ismi en fazla 150 karakter olabilir.");

            if (!string.IsNullOrEmpty(t.Birim) && t.Birim.Length > 50)
                throw new ArgumentException("Birim en fazla 50 karakter olabilir.");

            base.TUpdate(t);
        }
    }
}
