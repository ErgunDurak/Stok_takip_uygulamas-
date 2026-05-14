using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concreate
{
    public class Malzeme
    {
        [Key]
        public int MalzemeId { get; set; }

        [Required]
        [StringLength(150)]
        public string MalzemeAdi { get; set; }

        [StringLength(50)]
        public string Birim { get; set; } // adet, kg, litre, metre...

        [StringLength(250)]
        public string Aciklama { get; set; }

        // Navigation Property
        public List<Stok> Stoklar { get; set; }
        public List<Talep> Talepler { get; set; }
    }
}
