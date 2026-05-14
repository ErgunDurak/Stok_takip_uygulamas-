using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concreate
{
    public class Bolum
    {
        [Key]
        public int BolumId { get; set; }

        [Required]
        [StringLength(100)]
        public string BolumAdi { get; set; }

        [StringLength(250)]
        public string BolumAciklama { get; set; }

        // Navigation Property
        public List<Stok> Stoklar { get; set; }
        public List<Talep> Talepler { get; set; }
    }
}
