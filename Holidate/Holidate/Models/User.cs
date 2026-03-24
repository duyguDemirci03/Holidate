using System;
using System.ComponentModel.DataAnnotations;

namespace Holidate.Models
{
    public class User
    {
        public int UserId { get; set; }
        [Required, StringLength(100)]
        public string FullName { get; set; }
        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
