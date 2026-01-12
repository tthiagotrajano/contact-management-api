namespace ContactManagement.Interfaces
{
    public interface ICurrentUserService
    {
        long GetUserId();
        string? GetEmail();
        bool IsAuthenticated { get; }
    }
}
