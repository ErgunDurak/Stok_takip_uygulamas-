using EntityLayer.Concreate;

namespace DataAccessLayer.Abstract
{
    public interface ITalepDal : IGenericDal<Talep>
    {
        // Belirli bir bölüme ait talepleri getir
        List<Talep> GetByBolum(int bolumId);
    }
}
