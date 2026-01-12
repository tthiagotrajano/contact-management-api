using ContactManagement.Exceptions;
using ContactManagement.Interfaces;
using ContactManagement.Model;
using ContactManagement.ViewModel;
using AutoMapper;
using FluentValidation;
using ValidationException = ContactManagement.Exceptions.ValidationException;

namespace ContactManagement.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;
        private readonly IValidator<ContactViewModel> _validator;

        public ContactService(
            IContactRepository contactRepository,
            ICurrentUserService currentUser,
            IMapper mapper,
            IValidator<ContactViewModel> validator)
        {
            _contactRepository = contactRepository;
            _currentUser = currentUser;
            _mapper = mapper;
            _validator = validator;
        }

        public ContactViewModel Insert(ContactViewModel model)
        {
            _validator.ValidateAndThrow(model);

            var currentUserId = _currentUser.GetUserId();

            if (_contactRepository.ExistsPhoneForUser(model.Phone, currentUserId))
                throw new ValidationException("Number already exists for this user.");

            var contact = _mapper.Map<Contact>(model);
            contact.UserId = currentUserId;

            return _contactRepository.Insert(contact);
        }

        public ContactViewModel Update(long id, ContactViewModel model)
        {
            var currentUserId = _currentUser.GetUserId();

            _validator.ValidateAndThrow(model);

            var contact = _contactRepository.GetById(id, currentUserId);
            if (contact == null)
                throw new NotFoundException("Id not found.");

            ValidateUserAccess(contact.UserId);

            _mapper.Map(model, contact);

            if (!string.IsNullOrWhiteSpace(model.Phone) && model.Phone != contact.Phone)
            {
                if (_contactRepository.ExistsPhoneForUser(model.Phone, contact.UserId))
                    throw new ValidationException("The phone number already exists for this user.");
            }

            return _contactRepository.Update(contact);
        }

        public void Delete(long id)
        {
            var currentUserId = _currentUser.GetUserId();

            var contact = _contactRepository.GetById(id, currentUserId);
            if (contact == null)
                throw new NotFoundException("Id not found.");

            ValidateUserAccess(contact.UserId);

            _contactRepository.Delete(id);
        }

        public List<Contact> GetAll()
        {
            var currentUserId = _currentUser.GetUserId();
            return _contactRepository.GetAllByUser(currentUserId);
        }

        public Contact GetById(long id)
        {
            var currentUserId = _currentUser.GetUserId();

            var contact = _contactRepository.GetById(id, currentUserId);
            if (contact == null)
                throw new NotFoundException("Id not found.");

            ValidateUserAccess(contact.UserId);

            return contact;
        }

        private void ValidateUserAccess(long contactUserId)
        {
            var currentUserId = _currentUser.GetUserId();
            if (contactUserId != currentUserId)
                throw new ForbiddenException("Access Denied.");
        }
    }
}
