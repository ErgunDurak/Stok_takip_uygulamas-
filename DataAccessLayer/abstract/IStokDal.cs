using EntityLayer.Concreate;

namespace DataAccessLayer.Abstract
{
    public interface IStokDal : IGenericDal<Stok>
    {
        // Belirli bir bölüme ait stokları getir
        List<Stok> GetByBolum(int bolumId);
    }
}
