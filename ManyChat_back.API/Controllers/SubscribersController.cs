using ManyChat_back.Application.Commands.SubscriberCommands;
using ManyChat_back.Application.Queries.SubscriberQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    public class SubscribersController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ILogger<SubscribersController> _logger;

        public SubscribersController(
            IMediator mediator,
            ILogger<SubscribersController> logger
        )
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get-all-subscribers")]
      //  [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] GetAllSubscribersQuery query)
        {
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("create-subscriber")]
      //  [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateSubscriberCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
    }
}
