using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Commands.PostsCommandes;
using ManyChat_back.Application.Commands.RateCommands;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.Queries.facebook_Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    public class PostsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PostsController(IMediator mediator) => _mediator = mediator;

        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] CreatePostCommand cmd)
        //{
        //    var res = await _mediator.Send(cmd);
        //    return StatusCode(res.StatusCode, res);
        //}

        //[HttpPut]
        //public async Task<IActionResult> Update([FromBody] UpdatePostCommand cmd)
        //{
        //    var res = await _mediator.Send(cmd);
        //    return StatusCode(res.StatusCode, res);
        //}

        //[HttpDelete("{id:guid}")]
        //public async Task<IActionResult> Delete(Guid id)
        //{
        //    var res = await _mediator.Send(new DeletePostCommand { Id = id });
        //    return StatusCode(res.StatusCode, res);
        //}

        //[HttpGet]
        //public async Task<IActionResult> GetAll([FromQuery] GetAllPostsQuery q)
        //{
        //    var res = await _mediator.Send(q);
        //    return StatusCode(res.StatusCode, res);
        //}

        //[HttpGet("{id:guid}")]
        //public async Task<IActionResult> GetById(Guid id)
        //{
        //    var res = await _mediator.Send(new GetPostByIdQuery { Id = id });
        //    return StatusCode(res.StatusCode, res);
        //}

        [HttpPost("create-user")]
        public async Task<IActionResult> CreatePost([FromBody] PostCreateDto postDto)
        {
            var command = new CreatePostCommand { Post = postDto };
            var result = await _mediator.Send(command);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(string id, [FromBody] PostUpdateDto postDto)
        {
            var command = new UpdatePostCommand { Post = postDto };
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-post/{id}")]
        public async Task<IActionResult> DeletePost(Guid id, [FromQuery] string? accessToken)
        {
            var command = new DeletePostCommand { Id = id, PageAccessToken = accessToken };
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }   
    }
}
