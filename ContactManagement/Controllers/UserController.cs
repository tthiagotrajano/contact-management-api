using ContactManagement.Interfaces;
using ContactManagement.Responses;
using ContactManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ApiErrorResponse))]
        public IActionResult Insert(UserViewModel userViewModel)
        {
            _userService.Insert(userViewModel);
            return Ok();
        }
    }
}
