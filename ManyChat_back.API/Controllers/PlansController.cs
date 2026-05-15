using ManyChat_back.Application.Commands.PlanCommands;
using ManyChat_back.Application.Queries.PlanQueries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    public class PlansController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PlansController> _logger;

        public PlansController(IMediator mediator, ILogger<PlansController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get-all-plans")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllPlansQuery query)
        {
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get-plan-by-id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetPlanByIdQuery { Id = id });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("create-plan")]
        public async Task<IActionResult> Create([FromBody] CreatePlanCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("update-plan/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePlanCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-plan/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeletePlanCommand { Id = id });
            return StatusCode(result.StatusCode, result);
        }
    }
}
