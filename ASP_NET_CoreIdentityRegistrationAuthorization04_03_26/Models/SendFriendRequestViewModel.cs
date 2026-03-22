using System.ComponentModel.DataAnnotations;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class SendFriendRequestViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "User email")]
        public string Email { get; set; } = string.Empty;
    }
}
