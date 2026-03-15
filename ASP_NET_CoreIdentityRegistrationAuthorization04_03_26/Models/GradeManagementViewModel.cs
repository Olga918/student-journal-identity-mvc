using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class GradeManagementViewModel
    {
        [Required]
        [Display(Name = "Student")]
        public string StudentId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }

        [Range(0, 100)]
        [Display(Name = "Grade")]
        public int Grade { get; set; }

        [StringLength(500)]
        [Display(Name = "Comment")]
        public string? Comment { get; set; }

        public List<SelectListItem> Students { get; set; } = new();
        public List<SelectListItem> Subjects { get; set; } = new();
    }
}
