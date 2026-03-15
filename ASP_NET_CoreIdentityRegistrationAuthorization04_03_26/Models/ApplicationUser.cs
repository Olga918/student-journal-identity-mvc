using Microsoft.AspNetCore.Identity;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public int? BirthYear { get; set; }
        public ICollection<Note> Notes { get; set; } = new List<Note>();
        public ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
        public ICollection<GradeEntry> GradeEntries { get; set; } = new List<GradeEntry>();
    }
}
