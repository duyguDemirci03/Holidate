using System.ComponentModel.DataAnnotations;

namespace Holidate.Models
{
    public class ContactMessage
    {
        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        public string Name { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Konu seçiniz")]
        public string Topic { get; set; }

        [Required(ErrorMessage = "Mesaj boş bırakılamaz")]
        public string Message { get; set; }

        public bool Consent { get; set; }
    }
}
