using EntityLayer.Concreate;

namespace BusinnesLayer.Abstract
{
    public interface ITalepService : IGenericService<Talep>
    {
        List<Talep> BolumeTalepleriGetir(int bolumId);
    }
}
