using System;
using System.ComponentModel.DataAnnotations;

namespace Holidate.Models
{
    public class BookingDraft
    {
        public int BookingDraftId { get; set; }

        [Required]
        public int HotelId { get; set; }

        // İstersen sonra FK bağlarız; şimdilik id yeter
        public string RoomType { get; set; }  // standart/aile/deluxe/suite

        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        public int Nights { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }

        public decimal PricePerNight { get; set; } // o anki fiyatı da sakla
        public decimal RoomMultiplier { get; set; } // 1, 1.25 vs
        public decimal TotalPrice { get; set; } // DB'de final toplam

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Login sistemi varsa ileride ilişkilendirirsin
        public int? UserId { get; set; }
        public virtual Hotel Hotel { get; set; }

    }
}
