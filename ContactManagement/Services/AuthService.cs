using ContactManagement.Interfaces;
using ContactManagement.Model;
using ContactManagement.ViewModel;

namespace ContactManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;

        public AuthService(IUserService userService, ITokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        public TokenViewModel getToken(AuthViewModel authViewModel)
        {
            User user = _userService.Login(authViewModel);

            return _tokenService.GenerateToken(user);
        }
    }
}
