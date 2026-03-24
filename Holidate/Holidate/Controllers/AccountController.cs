using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Holidate.Models;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;

namespace Holidate.Controllers
{
    public class AccountController : Controller
    {
        private HolidateDB db = new HolidateDB();
        // Yardımcı: şifreyi hashle (en azından SHA256 kullanalım)
        private string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return System.BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
        // GET: /Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string fullName, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Tüm alanları doldurunuz.";
                return View();
            }

            if (db.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "Bu e-posta ile zaten kayıt var.";
                return View();
            }

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = HashPassword(password),
                IsAdmin = false // herkes normal kullanıcı
            };

            db.Users.Add(user);
            db.SaveChanges();

            return RedirectToAction("Login");
        }

        // GET: /Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            var hash = HashPassword(password);
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == hash);

            if (user == null)
            {
                ViewBag.Error = "E-posta veya şifre hatalı.";
                return View();
            }

            // FormsAuth cookie (Authorize için)
            FormsAuthentication.SetAuthCookie(user.Email, false);

            // Session'a kullanıcı bilgisi
            Session["UserId"] = user.UserId;
            Session["UserName"] = user.FullName;
            Session["IsAdmin"] = user.IsAdmin;

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }


        public ActionResult Hotels()
        {
            // 1) Hiç giriş yapmamışsa login sayfasına gönder
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2) Giriş yapmış ama admin değilse 401 / 403 döndür
            if (Session["IsAdmin"] == null || !(bool)Session["IsAdmin"])
            {
                // 401:
                // return new HttpStatusCodeResult(401, "Bu sayfayı görüntüleme yetkiniz yok.");

                // Gerçek hayata daha uygun (Forbidden) olan:
                return new HttpStatusCodeResult(403, "Bu sayfayı görüntüleme yetkiniz yok.");
            }

            // 3) Buraya geldiyse admin'dir → sayfayı göster
            return View();
        }

    }
}
