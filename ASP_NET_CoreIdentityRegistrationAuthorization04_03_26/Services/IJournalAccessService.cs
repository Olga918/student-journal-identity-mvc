namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Services
{
    public interface IJournalAccessService
    {
        bool CanManageJournal(string? email);
    }
}
