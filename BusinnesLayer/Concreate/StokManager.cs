using BusinnesLayer.Abstract;
using DataAccessLayer.Repositories;
using EntityLayer.Concreate;

using DataAccessLayer.Abstract;

namespace BusinnesLayer.Concreate
{
    public class StokManager : GenericManager<Stok>, IStokService
    {
        private readonly IStokDal _stokDal;

        public StokManager(IStokDal stokDal) : base(stokDal)
        {
            _stokDal = stokDal;
        }

        public override void TAdd(Stok t)
        {
            if (t.Miktar < 0)
                throw new ArgumentException("Stok miktarı 0'dan küçük olamaz.");

            if (t.BolumId <= 0)
                throw new ArgumentException("Geçerli bir bölüm seçilmelidir.");

            if (t.MalzemeId <= 0)
                throw new ArgumentException("Geçerli bir malzeme seçilmelidir.");

            base.TAdd(t);
        }

        public override void TUpdate(Stok t)
        {
            if (t.Miktar < 0)
                throw new ArgumentException("Stok miktarı 0'dan küçük olamaz.");

            if (t.BolumId <= 0)
                throw new ArgumentException("Geçerli bir bölüm seçilmelidir.");

            if (t.MalzemeId <= 0)
                throw new ArgumentException("Geçerli bir malzeme seçilmelidir.");

            base.TUpdate(t);
        }

        public List<Stok> BolumeStoklariGetir(int bolumId) => _stokDal.GetByBolum(bolumId);
    }
}
