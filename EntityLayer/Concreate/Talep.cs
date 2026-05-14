using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concreate
{
    public class Talep
    {
        [Key]
        public int TalepId { get; set; }

        [Required]
        public int BolumId { get; set; }

        [Required]
        public int MalzemeId { get; set; }

        [Required]
        public int TalepMiktari { get; set; }

        public int KarsilananMiktar { get; set; } = 0; // Sevk edilen miktar

        public DateTime TalepTarihi { get; set; } = DateTime.Now;

        // "Beklemede", "Onaylandı", "Reddedildi"
        [StringLength(50)]
        public string Durum { get; set; } = "Beklemede";

        [StringLength(250)]
        public string Aciklama { get; set; }

        // Navigation Properties
        public Bolum Bolum { get; set; }
        public Malzeme Malzeme { get; set; }
    }
}
