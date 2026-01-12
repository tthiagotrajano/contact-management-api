using ContactManagement.Exceptions;
using ContactManagement.Interfaces;
using ContactManagement.ViewModel;
using AutoMapper;
using FluentValidation;
using ValidationException = ContactManagement.Exceptions.ValidationException;

namespace ContactManagement.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<UserViewModel> _validator;

        public UserService(
            IUserRepository userRepository,
            IMapper mapper,
            IValidator<UserViewModel> validator)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public User Login(AuthViewModel authViewModel)
        {
            User? user = _userRepository.GetByEmail(authViewModel.Email);

            if (user == null)
                throw new NotFoundException("User not found.");

            if (!user.CheckPassword(authViewModel.Password))
                throw new NotFoundException("Invalid password.");

            return user;
        }

        public void Insert(UserViewModel userViewModel)
        {
            _validator.ValidateAndThrow(userViewModel);

            if (_userRepository.GetByEmail(userViewModel.Email) != null)
                throw new ValidationException("User with this email already exists.");

            User user = _mapper.Map<User>(userViewModel);
            user.SetPassword(userViewModel.Password);

            _userRepository.Insert(user);
        }
    }
}
