using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concreate
{
    public class Stok
    {
        [Key]
        public int StokId { get; set; }

        [Required]
        public int BolumId { get; set; }

        [Required]
        public int MalzemeId { get; set; }

        public int Miktar { get; set; }

        // Navigation Properties
        public Bolum Bolum { get; set; }
        public Malzeme Malzeme { get; set; }
    }
}
