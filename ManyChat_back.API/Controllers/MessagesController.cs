using ManyChat_back.Application.Commands.MessageCommands;
using ManyChat_back.Application.Queries.MessageQueries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    public class MessagesController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MessagesController> _logger;

        public MessagesController(IMediator mediator, ILogger<MessagesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get-all-messages")]
        //   [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] GetAllMessagesQuery query)
        {
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("create-message")]
        //   [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Create([FromBody] CreateMessageCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-message/{id}")]
        //   [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteMessageCommand { Id = id };
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
    }
}
