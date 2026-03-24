using System.ComponentModel.DataAnnotations;

namespace Holidate.Models
{
    public class Hotel
    {
        public int HotelId { get; set; }   // PK
        [Required]
        public string Name { get; set; }   // Otel adı
        public string City { get; set; }   // Şehir
        public string Country { get; set; } // Ülke
        public int Stars { get; set; }     // Yıldız sayısı (3,4,5 vs.)
        public decimal PricePerNight { get; set; } // Gecelik fiyat
        public string ImageUrl { get; set; } // Otel resmi (link)
        public string Description { get; set; } // Açıklama

        public string AccommodationType { get; set; }   // Konaklama Tipi
        public string AccommodationNotes { get; set; }  // Konaklama Açıklaması
        public string GeneralInfo { get; set; }   // Otel genel açıklama
        public string LocationInfo { get; set; }   // Konum açıklaması
        public string Facilities { get; set; } // Otel özellikleri (virgülle ayırırsın)
        public string FreeActivities { get; set; }  // Ücretsiz aktiviteler
        public string PaidActivities { get; set; }  // Ücretli aktiviteler
        public string OtherNotes { get; set; }  // Diğer notlar

        public bool HasStandart { get; set; } = true; // Varsayılan açık
        public bool HasFamily { get; set; }
        public bool HasDeluxe { get; set; }
        public bool HasSuite { get; set; }
    }
}
