using ManyChat_back.Application.Commands.DiscountCommands;
using ManyChat_back.Application.Queries.DiscountQueries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{

    public class DiscountsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DiscountsController> _logger;

        public DiscountsController(IMediator mediator, ILogger<DiscountsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // ✅ Create
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateDiscountCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        // ✅ Update
        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDiscountCommand command)
        {
            if (id != command.Id)
                return BadRequest("Mismatched Discount ID.");

            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        // ✅ Delete
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteDiscountCommand(id));
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllDiscountsQuery query)
        {
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetDiscountByIdQuery { Id = id });

            return StatusCode(result.StatusCode, result);
        }
    }
}

