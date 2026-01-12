using ContactManagement.Model;
using ContactManagement.ViewModel;

namespace ContactManagement.Interfaces
{
    public interface IContactService
    {
        ContactViewModel Insert(ContactViewModel model);
        ContactViewModel Update(long id, ContactViewModel model);
        void Delete(long id);
        List<Contact> GetAll();
        Contact GetById(long id);
    }
}
