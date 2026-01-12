using ContactManagement.Model;
using ContactManagement.ViewModel;

namespace ContactManagement.Interfaces
{
    public interface ITokenService
    {
        TokenViewModel GenerateToken(User user);
    }
}
