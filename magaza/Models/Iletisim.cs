using System.ComponentModel.DataAnnotations;

namespace magaza.Models
{
    public class Iletisim
    {
        [Key]
        public int IletisimId { get; set; }

        [Required(ErrorMessage = "Ad boş geçilemez")]
        [StringLength(50)]
        public string? Ad { get; set; }

        [Required(ErrorMessage = "Soyad boş geçilemez")]
        [StringLength(50)]
        public string? Soyad { get; set; }

        [Required(ErrorMessage = "Mail adresi boş geçilemez")]
        [EmailAddress(ErrorMessage = "Geçerli bir mail adresi giriniz")]
        [StringLength(100)]
        public string? MailAdresi { get; set; }

        [Required(ErrorMessage = "Konu boş geçilemez")]
        [StringLength(100)]
        public string? Konu { get; set; }

        [Required(ErrorMessage = "Mesaj boş geçilemez")]
        [StringLength(1000)]
        public string? Mesaj { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}