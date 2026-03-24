using System;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Holidate.Models;

namespace Holidate.Helpers
{
    public static class AdminSeeder
    {
        private static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public static void EnsureAdminUser()
        {
            using (var db = new HolidateDB())
            {
                var adminEmail = ConfigurationManager.AppSettings["AdminEmail"];
                var adminPassword = ConfigurationManager.AppSettings["AdminPassword"];
                var adminFullName = ConfigurationManager.AppSettings["AdminFullName"];

                if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                    return;

                var existing = db.Users.FirstOrDefault(u => u.Email == adminEmail);
                if (existing != null)
                {
                    // Varsa IsAdmin olduğundan emin ol
                    if (!existing.IsAdmin)
                    {
                        existing.IsAdmin = true;
                        db.SaveChanges();
                    }
                    return;
                }

                // Yoksa yeni admin oluştur
                var admin = new User
                {
                    FullName = adminFullName ?? "Admin",
                    Email = adminEmail,
                    PasswordHash = HashPassword(adminPassword),
                    IsAdmin = true,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(admin);
                db.SaveChanges();
            }
        }
    }
}
