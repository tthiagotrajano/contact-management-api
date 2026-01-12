using ContactManagement.Model;
using ContactManagement.ViewModel;

namespace ContactManagement.Interfaces
{
    public interface IUserService
    {
        User Login(AuthViewModel authViewModel);
        void Insert(UserViewModel user);
    }
}
