using System.ComponentModel.DataAnnotations;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class UserPost
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(8000)]
        public string? Content { get; set; }

        public PostVisibility Visibility { get; set; }

        /// <summary>Moderator can hide public posts from the main feed.</summary>
        public bool IsHiddenByModerator { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public string AuthorId { get; set; } = string.Empty;
        public ApplicationUser? Author { get; set; }
    }
}
