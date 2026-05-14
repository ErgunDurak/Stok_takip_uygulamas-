using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concreate
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        [Required]
        [StringLength(50)]
        public string Password { get; set; }
        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "User";
    }
}
