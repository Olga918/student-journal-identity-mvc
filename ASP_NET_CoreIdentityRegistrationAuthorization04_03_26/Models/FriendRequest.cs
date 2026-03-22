using System.ComponentModel.DataAnnotations;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class FriendRequest
    {
        public int Id { get; set; }

        [Required]
        public string RequesterId { get; set; } = string.Empty;
        public ApplicationUser? Requester { get; set; }

        [Required]
        public string AddresseeId { get; set; } = string.Empty;
        public ApplicationUser? Addressee { get; set; }

        public FriendRequestStatus Status { get; set; } = FriendRequestStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
