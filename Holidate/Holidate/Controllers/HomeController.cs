using Holidate.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;



namespace Holidate.Controllers
{
    public class HomeController : Controller
    {

        private HolidateDB db = new HolidateDB();
        public ActionResult Index()
        {

            return View();
        }
        public ActionResult Campaign()
        {
            // Rastgele 10 otel seç
            var hotels = db.Hotels
                           .OrderBy(h => Guid.NewGuid())
                           .Take(10)
                           .ToList();

            return View(hotels);   // Views/Home/Campaign.cshtml
        }
        public ActionResult About()
        {
            ViewBag.Title = "Hakkımızda";
            return View();
        }
        [HttpGet]
        public ActionResult Contact()
        {
            ViewBag.Title = "İletişim";
            return View();
        }

        // FORM GÖNDERİLEN POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // ŞİMDİLİK SADECE BAŞARILI MESAJI
            ViewBag.Success = "Mesajınız başarıyla gönderildi. En kısa sürede size dönüş yapacağız.";

            // İleride: DB'ye kaydet / mail gönder
            return View();
        }



        public ActionResult Hotel_List(
             DateTime? checkIn,
             DateTime? checkOut,
             string destination = null,
             int? adults = null,
             int? children = null)
        {
            var hotels = db.Hotels.AsQueryable();

            // Şehir / bölge girildiyse filtrele
            if (!string.IsNullOrWhiteSpace(destination))
            {
                hotels = hotels.Where(h =>
                    h.City.Contains(destination) ||
                    h.Country.Contains(destination) ||
                    h.Name.Contains(destination));
            }

            var hotelList = hotels.OrderBy(h => h.HotelId).ToList();

            // ---- Gece sayısı ----
            int nights = 0;
            if (checkIn.HasValue && checkOut.HasValue)
            {
                nights = (int)(checkOut.Value.Date - checkIn.Value.Date).TotalDays;
                if (nights < 0) nights = 0;
            }

            // ---- Kişi sayısı ----
            int a = adults ?? 0;
            int c = children ?? 0;
            int totalPeople = a + c;

            // Tarih seçilmiş ama kişi seçilmemişse: varsayılan 2 kişi
            if (nights > 0 && totalPeople <= 0)
            {
                totalPeople = 2;
            }

            // ViewBag'ler (fiyat ve formu doldurmak için)
            ViewBag.Nights = nights;
            ViewBag.TotalPeople = totalPeople;

            ViewBag.CheckIn = checkIn?.ToString("yyyy-MM-dd");
            ViewBag.CheckOut = checkOut?.ToString("yyyy-MM-dd");
            ViewBag.Destination = destination;
            ViewBag.Adults = adults;
            ViewBag.Children = children;

            return View(hotelList);
        }



        public ActionResult Info(int id, int? draftId, int? nights, int? people)
        {
            var hotel = db.Hotels.FirstOrDefault(x => x.HotelId == id);
            if (hotel == null) return HttpNotFound();

            int n = nights ?? 0;
            int p = people ?? 0;
            decimal totalPrice = 0m;

            if (n > 0 && p > 0)
            {
                totalPrice = hotel.PricePerNight * n * p;
            }

            // ViewBag ile bilgileri View'a taşı
            ViewBag.NightsForInfo = n;         // nights (gece) sayısını taşı
            ViewBag.PeopleForInfo = p;         // people (kişi) sayısını taşı
            ViewBag.TotalPriceForInfo = totalPrice;

            if (draftId != null)
            {
                var draft = db.BookingDrafts.FirstOrDefault(x => x.BookingDraftId == draftId && x.HotelId == id);
                if (draft != null)
                {
                    ViewBag.DraftTotal = draft.TotalPrice;
                    ViewBag.DraftRoom = draft.RoomType;
                    ViewBag.DraftNights = draft.Nights;
                    ViewBag.DraftPeople = draft.Adults + draft.Children;
                }
            }

            return View("~/Views/Home/Hotel_Info.cshtml", hotel);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDraft(int hotelId, string roomType, int nights, int adults, int children, string checkIn, string checkOut, decimal roomMultiplier)
        {
            var hotel = db.Hotels.Find(hotelId);
            if (hotel == null) return HttpNotFound();

            // Fiyatı Sunucu Tarafında Tekrar Hesapla (En Güvenli Yol)
            int totalPeople = adults + children;
            decimal calculatedTotal = hotel.PricePerNight * nights * totalPeople * roomMultiplier;

            var draft = new BookingDraft
            {
                HotelId = hotelId,
                RoomType = roomType,
                Nights = nights,
                Adults = adults,
                Children = children,
                CheckIn = DateTime.TryParse(checkIn, out var d1) ? d1 : (DateTime?)null,
                CheckOut = DateTime.TryParse(checkOut, out var d2) ? d2 : (DateTime?)null,
                RoomMultiplier = roomMultiplier,
                TotalPrice = calculatedTotal, // Doğru hesaplanan tutar
                CreatedAt = DateTime.Now
            };

            db.BookingDrafts.Add(draft);
            db.SaveChanges();

            return RedirectToAction("Payment", new { draftId = draft.BookingDraftId });
        }


        // *** YENİ METOT: Ödeme Ekranı (Şimdilik boş bir sayfa dönecek) ***
        public ActionResult Payment(int draftId)
        {
              var draft = db.BookingDrafts.FirstOrDefault(x => x.BookingDraftId == draftId);
                if (draft == null) return HttpNotFound();

            return View(draft); // Payment.cshtml modeli BookingDraft olmalı (sende doğru)
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Pay(int draftId, string FullName, string Email, string Phone,
                        string Country, string City, string Zip, string AddressLine,
                        string CardNumber, string Expiry, string Cvv)
        {
            var draft = db.BookingDrafts.FirstOrDefault(x => x.BookingDraftId == draftId);
            if (draft == null) return HttpNotFound();

            // --- Basit sunucu tarafı kontroller (demo) ---
            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Phone) ||
                string.IsNullOrWhiteSpace(AddressLine) || string.IsNullOrWhiteSpace(City) || string.IsNullOrWhiteSpace(Zip))
            {
                TempData["PayError"] = "Lütfen müşteri ve adres bilgilerini eksiksiz doldurun.";
                return RedirectToAction("Payment", new { draftId });
            }

            // Kart doğrulama (demo): sadece uzunluk kontrolü
            var digits = new string((CardNumber ?? "").Where(char.IsDigit).ToArray());
            if (digits.Length != 16 || string.IsNullOrWhiteSpace(Expiry) || string.IsNullOrWhiteSpace(Cvv))
            {
                TempData["PayError"] = "Kart bilgilerini kontrol edin (Kart no / Son Kullanma / CVV).";
                return RedirectToAction("Payment", new { draftId });
            }

          
            // Burada ödeme başarılı kabul edip bir "başarılı" sayfasına yönlendirelim:
            return RedirectToAction("PaymentSuccess", new { draftId });
        }

        public ActionResult PaymentSuccess(int draftId)
        {
            var draft = db.BookingDrafts
                  .Include(x => x.Hotel)
                  .FirstOrDefault(x => x.BookingDraftId == draftId);
            if (draft == null) return HttpNotFound();

            return View(draft); // Views/Home/PaymentSuccess.cshtml
        }




    }
}