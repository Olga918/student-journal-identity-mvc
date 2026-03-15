using System.ComponentModel.DataAnnotations;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class ProfileViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Full name")]
        [StringLength(120)]
        public string? FullName { get; set; }

        [Required]
        [Display(Name = "First name")]
        [StringLength(80)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last name")]
        [StringLength(80)]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Birth year")]
        [Range(1900, 2100)]
        public int? BirthYear { get; set; }

        public List<BlogPost> MyPosts { get; set; } = new();
    }
}
