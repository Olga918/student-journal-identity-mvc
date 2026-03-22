using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class AdminUserEditViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsLockedOut { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }

        public List<SelectListItem> RoleSelections { get; set; } = new();
    }
}
