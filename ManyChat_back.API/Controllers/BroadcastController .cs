using ManyChat_back.Application.Commands.BroadcastCommand;
using ManyChat_back.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BroadcastController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<BroadcastController> _logger;

        public BroadcastController(IMediator mediator, ILogger<BroadcastController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// </summary>
        [HttpPost("send-now")]
        public async Task<IActionResult> SendNow([FromBody] CreateBroadcastCommand command)
        {
            try
            {
                command.PublishAt = null; 
                var result = await _mediator.Send(command);

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while sending immediate broadcast.");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// ⏰ جدولة بث ليُرسل في وقت لاحق (scheduled broadcast)
        /// </summary>
        [HttpPost("schedule")]
        public async Task<IActionResult> Schedule([FromBody] CreateBroadcastCommand command)
        {
            try
            {
                if (command.PublishAt == null)
                    return BadRequest(new { Message = "You must specify a PublishAt date for scheduling." });

                var result = await _mediator.Send(command);

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while scheduling broadcast.");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// 📋 (اختياري) عرض كل البثوث المجدولة
        /// </summary>
        [HttpGet("scheduled")]
        public async Task<IActionResult> GetScheduled([FromServices] IUnitOfWork uow)
        {
            var broadcasts = await uow.Broadcasts.GetItemsWithExs(b => b.Status == "Scheduled");
            return Ok(broadcasts);
        }
    }
}

