using EntityLayer.Concreate;

namespace BusinnesLayer.Abstract
{
    public interface IStokService : IGenericService<Stok>
    {
        List<Stok> BolumeStoklariGetir(int bolumId);
    }
}
