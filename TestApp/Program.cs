using System;
using DataAccessLayer.Concreate;
using EntityLayer.Concreate;

try
{
    using var c = new Context();
    var talep = new Talep
    {
        BolumId = 3,
        MalzemeId = 3,
        TalepMiktari = 4,
        Aciklama = "test",
        TalepTarihi = DateTime.Now,
        Durum = "Beklemede",
        KarsilananMiktar = 0
    };
    c.Add(talep);
    c.SaveChanges();
    Console.WriteLine("Basarili! " + talep.TalepId);
}
catch (Exception ex)
{
    Console.WriteLine("HATA: " + ex.Message);
    if (ex.InnerException != null) Console.WriteLine("IC HATA: " + ex.InnerException.Message);
}
