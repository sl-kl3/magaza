using System.ComponentModel.DataAnnotations;

namespace magaza.Models
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }

        [Required(ErrorMessage = "Boş Geçilemez")]
        public string? KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Boş Geçilemez")]
        public string? Sifre { get; set; }

        public bool onay { get; set; } = true;
    }
}