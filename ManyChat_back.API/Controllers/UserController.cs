using ManyChat_back.Application.Commands.UserCommands;
using ManyChat_back.Application.Queries.UserQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    public class UserController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UserController> _logger;

        public UserController(IMediator mediator, ILogger<UserController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPut("update-user/{userId}")]
        //[Authorize]
        public async Task<IActionResult> UpdateUser(
            string userId,
            [FromBody] UpdateUserCommand command
        )
        {
            command.UserId = userId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("update-password/{userId}")]
        //[Authorize]
        public async Task<IActionResult> UpdatePassword(
            string userId,
            [FromBody] UpdatePasswordCommand command
        )
        {
            command.UserId = userId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get-user/{userId}")]
        //  [Authorize]
        public async Task<IActionResult> GetUser(string userId)
        {
            var query = new GetUserByIdQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get-all-users")]
        //  [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers([FromQuery] GetAllUsersQuery query)
        {
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-user/{userId}")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var command = new DeleteUserCommand { UserId = userId };
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("confirm-email-status/{userId}")]
        //  [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ConfirmEmailStatus(string userId)
        {
            var command = new ConfirmEmailStatusCommand { UserId = userId };
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        // check user connect facebook or not
        // authored: user himself or admin
        [HttpGet("is-facebook-connected/{userId}")]
        public async Task<IActionResult> IsFacebookConnected(string userId)
        {
            var query = new IsFacebookConnectedQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }
    }
}
