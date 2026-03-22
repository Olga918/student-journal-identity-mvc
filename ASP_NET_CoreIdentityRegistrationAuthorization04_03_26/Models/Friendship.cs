using System.ComponentModel.DataAnnotations;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    /// <summary>Directed edge: UserId considers FriendUserId a friend (mutual pair stored twice).</summary>
    public class Friendship
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required]
        public string FriendUserId { get; set; } = string.Empty;
        public ApplicationUser? Friend { get; set; }
    }
}
