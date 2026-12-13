
      
using System.ComponentModel.DataAnnotations;

namespace CineBook.Models
    {
        public class Admin
        {
            public int Id { get; set; }

            [Required]
            public string Name { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string PasswordHash { get; set; } = string.Empty;
        }
    }



