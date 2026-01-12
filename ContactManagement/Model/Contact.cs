using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContactManagement.Model
{
    public class Contact
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public long UserId { get; set; }
        public DateTimeOffset? CreateDate { get; private set; }
        public DateTimeOffset? UpdateDate { get; private set; }

        public Contact() { }

        public Contact(string name, string email, string phone, long userId)
        {
            this.Name = name;
            this.Email = email;
            this.Phone = phone;
            this.UserId = userId;
            this.CreateDate = DateTime.UtcNow;
        }

        public void UpdateName(string name)
        {
            Name = name;
            UpdateDate = DateTime.UtcNow;
        }

        public void UpdateEmail(string email)
        {
            Email = email;
            UpdateDate = DateTime.UtcNow;
        }

        public void UpdatePhone(string phone)
        {
            Phone = phone;
            UpdateDate = DateTime.UtcNow;
        }
    }
}
