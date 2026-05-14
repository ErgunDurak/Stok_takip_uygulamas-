using System;
using DataAccessLayer.Concreate;
using EntityLayer.Concreate;

namespace TestDb2 {
class Program { static void Main() {
    using var c = new Context();
    var talep = new Talep {
        BolumId = 3, MalzemeId = 3, TalepMiktari = 4, Aciklama = "test", Durum = "Beklemede", KarsilananMiktar = 0
    };
    c.Add(talep);
    try { c.SaveChanges(); Console.WriteLine("SUCCESS ID=" + talep.TalepId); }
    catch(Exception ex) { Console.WriteLine("ERROR: " + (ex.InnerException?.Message ?? ex.Message)); }
}
}
}
