using ContactManagement.Interfaces;
using ContactManagement.Responses;
using ContactManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        public readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ApiErrorResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiErrorResponse))]
        public ActionResult<TokenViewModel> Login([FromBody] AuthViewModel authViewModel)
        {
            TokenViewModel token = _authService.getToken(authViewModel);
            return Ok(token);
        }
    }
}
