using ContactManagement.Model;
using ContactManagement.ViewModel;

namespace ContactManagement.Interfaces
{
    public interface IContactRepository
    {
        ContactViewModel Insert(Contact contact);
        ContactViewModel Update(Contact contact);
        void Delete(long id);
        Contact? GetById(long id, long userId);
        List<Contact> GetAllByUser(long userId);
        bool ExistsPhoneForUser(string phone, long userId);
    }
}
