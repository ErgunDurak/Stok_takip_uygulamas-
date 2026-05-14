using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityLayer.Concreate
{
    public class MalzemeOneri
    {
        [Key]
        public int OneriId { get; set; }

        [Required(ErrorMessage = "Malzeme adı boş geçilemez.")]
        [StringLength(100)]
        public string MalzemeAdi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        public int Miktar { get; set; } = 0;

        public int OnerenBolumId { get; set; }
        
        [ForeignKey("OnerenBolumId")]
        public virtual Bolum OnerenBolum { get; set; }

        public string Durum { get; set; } = "Beklemede"; // Beklemede, Onaylandı, Reddedildi

        [StringLength(500)]
        public string YoneticiCevabi { get; set; } // Red veya Onay durumu için açıklama

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}
