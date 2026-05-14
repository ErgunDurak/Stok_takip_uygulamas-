using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    // Generic bir interface tanımlıyoruz
    // T: Herhangi bir entity (Blog, Category vb.) olabilir
    // where T : class → sadece referans tipler (class) kullanılabilir
    public interface IGenericDal<T> where T : class
    {
        // Yeni bir veri ekleme işlemi
        void Insert(T t);

        // Var olan veriyi silme işlemi
        void Delete(T t);

        // Var olan veriyi güncelleme işlemi
        void Update(T t);

        // T tipindeki tüm verileri listeleme
        List<T> GetAll();

        // Id'ye göre tek bir veri getirme
        // Genelde primary key üzerinden çalışır
        T GetById(int id);
    }
}