using ContactManagement.ViewModel;

namespace ContactManagement.Interfaces
{
    public interface IAuthService
    {
        TokenViewModel getToken(AuthViewModel authViewModel);
    }
}
