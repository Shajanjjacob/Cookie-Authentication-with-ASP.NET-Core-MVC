using System.ComponentModel.DataAnnotations;

namespace MVCAuthenticationDemo.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public string? ProfileImage { get; set; } //We don't store the actual image in SQL Server. We store only something like: 8c1f9d5e-profile.jpg


    }
}
