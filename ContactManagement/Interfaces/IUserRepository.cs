using ContactManagement.Model;

namespace ContactManagement.Interfaces
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        void Insert(User user);
    }
}
