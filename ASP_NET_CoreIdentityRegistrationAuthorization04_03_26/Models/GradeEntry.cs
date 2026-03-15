using System.ComponentModel.DataAnnotations;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class GradeEntry
    {
        public int Id { get; set; }

        [Required]
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser? Student { get; set; }

        [Required]
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        [Range(0, 100)]
        public int Grade { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        [Required]
        [StringLength(256)]
        public string GradedByEmail { get; set; } = string.Empty;

        public DateTime GradedAt { get; set; } = DateTime.UtcNow;
    }
}
