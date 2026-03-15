using System.ComponentModel.DataAnnotations;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        public ICollection<GradeEntry> GradeEntries { get; set; } = new List<GradeEntry>();
    }
}
