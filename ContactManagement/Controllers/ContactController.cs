using ContactManagement.Interfaces;
using ContactManagement.Responses;
using ContactManagement.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.Controllers
{
    [ApiController]
    [Route("api/contact")]
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ApiErrorResponse))]
        [Authorize]
        public IActionResult Insert(ContactViewModel contactViewModel)
        {
            ContactViewModel contactViewModelResponse = _contactService.Insert(contactViewModel);
            return Ok(contactViewModelResponse);
        }

        [HttpPut("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ApiErrorResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiErrorResponse))]
        [Authorize]
        public IActionResult Update(long id, [FromBody] ContactViewModel contactViewModel)
        {
            ContactViewModel contactViewModelResponse = _contactService.Update(id, contactViewModel);
            return Ok(contactViewModelResponse);
        }

        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ApiErrorResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiErrorResponse))]
        [Authorize]
        public IActionResult Delete(long id)
        {
            _contactService.Delete(id);
            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Authorize]
        public IActionResult GetAll()
        {
            var contacts = _contactService.GetAll();
            return Ok(contacts);
        }

        [HttpGet("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiErrorResponse))]
        [Authorize]
        public IActionResult GetById(long id)
        {
            var contact = _contactService.GetById(id);
            return Ok(contact);
        }
    }
}
