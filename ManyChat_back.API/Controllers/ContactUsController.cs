using ManyChat_back.Application.Commands.ContactUsCommands;
using ManyChat_back.Application.Queries.ContactUsQueries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{

    public class ContactUsController : BaseController
    {
        private readonly IMediator _mediator;

        public ContactUsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create-contact-message")]
        public async Task<IActionResult> Create([FromBody] CreateContactUsCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get-all-contact-messages")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllContactUsQuery query)
        {
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get-contact-message/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetContactUsByIdQuery { Id = id });
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-contact-message/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteContactUsCommand { Id = id });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("update-contact-message/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateContactUsCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

    }
}
