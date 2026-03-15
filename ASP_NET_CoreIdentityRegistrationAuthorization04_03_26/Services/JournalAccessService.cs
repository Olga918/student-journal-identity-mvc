using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using Microsoft.Extensions.Options;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Services
{
    public class JournalAccessService : IJournalAccessService
    {
        private readonly IOptionsMonitor<AcademicJournalOptions> _options;

        public JournalAccessService(IOptionsMonitor<AcademicJournalOptions> options)
        {
            _options = options;
        }

        public bool CanManageJournal(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            var allowedEmails = _options.CurrentValue.AllowedEditors;
            return allowedEmails.Any(allowed =>
                string.Equals(allowed, email, StringComparison.OrdinalIgnoreCase));
        }
    }
}
