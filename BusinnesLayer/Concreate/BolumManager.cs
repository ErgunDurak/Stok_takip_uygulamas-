using BusinnesLayer.Abstract;
using DataAccessLayer.Repositories;
using EntityLayer.Concreate;

using DataAccessLayer.Abstract;

namespace BusinnesLayer.Concreate
{
    public class BolumManager : GenericManager<Bolum>, IBolumService
    {
        private readonly IBolumDal _bolumDal;

        public BolumManager(IBolumDal bolumDal) : base(bolumDal)
        {
            _bolumDal = bolumDal;
        }

        public override void TAdd(Bolum t)
        {
            if (string.IsNullOrWhiteSpace(t.BolumAdi))
                throw new ArgumentException("Bölüm adı boş geçilemez.");

            if (t.BolumAdi.Length > 100)
                throw new ArgumentException("Bölüm adı en fazla 100 karakter olabilir.");

            base.TAdd(t);
        }

        public override void TUpdate(Bolum t)
        {
            if (string.IsNullOrWhiteSpace(t.BolumAdi))
                throw new ArgumentException("Bölüm adı boş geçilemez.");

            if (t.BolumAdi.Length > 100)
                throw new ArgumentException("Bölüm adı en fazla 100 karakter olabilir.");

            base.TUpdate(t);
        }
    }
}
