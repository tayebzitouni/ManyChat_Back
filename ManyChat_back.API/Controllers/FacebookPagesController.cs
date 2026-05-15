using ManyChat_back.Application.Commands.FacebookPageCommands;
using ManyChat_back.Application.Queries.FacebookPageQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    public class FacebookPagesController : BaseController
    {
        private readonly IMediator _mediator;
        private ILogger<FacebookPagesController> _logger;

        public FacebookPagesController(IMediator mediator, ILogger<FacebookPagesController> logger)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet("get-all-facebook-pages")]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllFacebookPagesQuery();
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("get-page/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetFacebookPageByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("connect")]
        public async Task<IActionResult> ConnectPage([FromBody] CreateFacebookPageCommand cmd)
        {
            var result = await _mediator.Send(cmd);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPages()
        {
            var result = await _mediator.Send(new GetAllFacebookPagesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("update-page")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] UpdateFacebookPageCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-page/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteFacebookPageCommand { Id = id };
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        // get facebook pages to user by facebook access token
        [HttpGet("get-facebook-pages-by-access-token/{userId}")]
        public async Task<IActionResult> GetFacebookPagesByAccessToken(string userId)
        {
            var query = new GetFacebookPagesByAccessTokenCommand { UserId = userId };
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        // update facebook pages to user by facebook access token
        [HttpPut("update-facebook-pages-by-access-token/{userId}")]
        public async Task<IActionResult> UpdateFacebookPagesByAccessToken(string userId)
        {
            var query = new UpdateFacebookPagesByAccessTokenCommand { UserId = userId };
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }

        // subscribe facebook page to user by page id in app pot
        [HttpPost("subscribe-facebook-page-to-user/{userId}/{pageId}")]
        public async Task<IActionResult> SubscribeFacebookPageToUser(string userId, string pageId)
        {
            var command = new SubscribeFacebookPageToUserInAppPotCommand
            {
                UserId = userId,
                PageId = pageId,
            };
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        // get all facebook pages by user id
        [HttpGet("get-facebook-pages-by-user-id/{userId}")]
        public async Task<IActionResult> GetFacebookPagesByUserId(string userId)
        {
            var query = new GetFacebookPagesByUserIdQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }
    }
}
