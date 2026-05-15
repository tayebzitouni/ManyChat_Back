using ManyChat_back.Application.Commands.KeywordReplyCommands;
using ManyChat_back.Application.Queries.KeywordReplyQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    public class KeywordRepliesController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ILogger<KeywordRepliesController> _logger;

        public KeywordRepliesController(
            IMediator mediator,
            ILogger<KeywordRepliesController> logger
        )
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get-all-keyword-replies")]
       // [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] GetAllKeywordRepliesQuery query)
        {
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("create-keyword-reply")]
       // [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Create([FromBody] CreateKeywordReplyCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
    }
}
