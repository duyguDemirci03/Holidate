using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Holidate.Models;

namespace Holidate.Controllers
{

    public class HotelsController : Controller
    {
        private HolidateDB db = new HolidateDB();

        [Authorize]
        // GET: Hotels
        public ActionResult Index()
        {
           
            if (Session["IsAdmin"] == null || !(bool)Session["IsAdmin"])
            {
                return new HttpUnauthorizedResult();
                
            }

            // admin ise devam
            var hotels = db.Hotels.ToList();
            return View(hotels);
        }


        // GET: Hotels/Create  --> Boş form
        [Authorize]
        [HttpGet]
        public ActionResult Create()
        {
            if (Session["IsAdmin"] == null || !(bool)Session["IsAdmin"])
            
                return new HttpUnauthorizedResult();
            
            return View();

        }

        // POST: Hotels/Create --> Yeni otel kaydı
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Hotel hotel, string[] images)
        {
            if (Session["IsAdmin"] == null || !(bool)Session["IsAdmin"])
            {
                return new HttpUnauthorizedResult();
            } 

            if (images != null)
            {
                var list = images
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToArray();

                if (list.Length > 0)
                {
                    hotel.ImageUrl = string.Join("|", list);
                }
            }

            if (ModelState.IsValid)
            {
                db.Hotels.Add(hotel);           // YENİ kayıt
                db.SaveChanges();
                return RedirectToAction("Hotel_List", "Home");
            }

            return View(hotel);
        }

        // GET: Hotels/Edit/5  --> ID'li oteli bul, formda göster
        [Authorize]
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var hotel = db.Hotels.Find(id);

            if (hotel == null)
                return HttpNotFound();

            return View(hotel);   // Edit.cshtml'e Hotel modelini gönderiyor
        }

        // POST: Hotels/Edit/5  --> Var olan kaydı güncelle
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Hotel hotel, string[] images)
        {
            if (images != null)
            {
                var list = images
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToArray();

                if (list.Length > 0)
                {
                    hotel.ImageUrl = string.Join("|", list); 
                }
                else
                {
                    // Hepsi boşsa eski görselleri koru
                    hotel.ImageUrl = null;
                }
            }

            if (ModelState.IsValid)
            {
                db.Entry(hotel).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Hotel_List", "Home");
            }

            return View(hotel);
        }
        [Authorize]
        public ActionResult Delete(int id)
        {
            var hotel=db.Hotels.Find(id);
            if(hotel==null)
            {
                return HttpNotFound();
            }
            return View(hotel);
        }

        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var hotel = db.Hotels.Find(id);
            if (hotel != null)
            {
                db.Hotels.Remove(hotel);
                db.SaveChanges();
            }

            // Silince Hotel_List sayfasına dönsün
            return RedirectToAction("Hotel_List", "Home");
        }

       

    }
}
