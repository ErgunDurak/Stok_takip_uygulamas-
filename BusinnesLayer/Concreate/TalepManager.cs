using BusinnesLayer.Abstract;
using EntityLayer.Concreate;
using DataAccessLayer.Abstract;

namespace BusinnesLayer.Concreate
{
    public class TalepManager : GenericManager<Talep>, ITalepService
    {
        private readonly ITalepDal _talepDal;

        public TalepManager(ITalepDal talepDal) : base(talepDal)
        {
            _talepDal = talepDal;
        }

        public override void TAdd(Talep t)
        {
            if (t.TalepMiktari <= 0)
                throw new ArgumentException("Talep miktarı 0'dan büyük olmalıdır.");

            if (t.BolumId <= 0)
                throw new ArgumentException("Geçerli bir bölüm seçilmelidir.");

            if (t.MalzemeId <= 0)
                throw new ArgumentException("Geçerli bir malzeme seçilmelidir.");

            // Durum varsayılan olarak "Beklemede" gelir
            if (string.IsNullOrEmpty(t.Durum))
                t.Durum = "Beklemede";

            base.TAdd(t);
        }

        public override void TUpdate(Talep t)
        {
            // MİKTAR KONTROLU (Ekside değilse ve geçerliyse izin ver)
            if (t.TalepMiktari < 0)
                throw new ArgumentException("Talep miktarı negatif olamaz.");

            if (t.BolumId <= 0)
                throw new ArgumentException("Geçerli bir bölüm seçilmelidir.");

            if (t.MalzemeId <= 0)
                throw new ArgumentException("Geçerli bir malzeme seçilmelidir.");

            // Durum kontrolü esnetildi (Dinamik durumlar için)
            if (string.IsNullOrEmpty(t.Durum))
                t.Durum = "Beklemede";

            base.TUpdate(t);
        }

        public List<Talep> BolumeTalepleriGetir(int bolumId) => _talepDal.GetByBolum(bolumId);
    }
}
