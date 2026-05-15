using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Commands.PostsCommandes;
using ManyChat_back.Application.DTOS.FacebookDtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ManyChat_back.API.Controllers
{
    public class FacebookController : BaseController
    {
        private readonly ILogger<FacebookController> _logger;
        private readonly IConfiguration _configuration;

        private readonly string url =
            "https://graph.facebook.com/v24.0/me/messenger_profile?access_token=";

        private readonly string url_messages =
            "https://graph.facebook.com/v24.0/{0}/messages?access_token=EAALbRYBUs9oBPlmd3M4Pw7RZBUjvNf4nZA9EWIJkZCNYthsv1C6gPtDI65K9UcOAH3AJ73LoN0QTMEISJcwmdHXKVQPE6BtQIq6ZCbfZBNHxrvI6GsrjkUhtVnkD4jfToeQVwmu1K4aYDn0CIZCEcfBRwkAW0K9G7gnlaHnIQ2roW5xzCDwBPXHpGv5u1kn1RLVlx2lV9Q";

        private readonly HttpClient _httpClient;

        private readonly IMediator _mediator;

        public FacebookController(
            ILogger<FacebookController> logger,
            IConfiguration configuration,
            HttpClient httpClient,
            IMediator mediator
        )
        {
            _logger = logger;
            _configuration = configuration;
            _httpClient = httpClient;
            _mediator = mediator;
        }

        [HttpGet("webhook")]
        public IActionResult VerifyWebhook(
            [FromQuery(Name = "hub.mode")] string hub_mode,
            [FromQuery(Name = "hub.challenge")] string hub_challenge,
            [FromQuery(Name = "hub.verify_token")] string hub_verify_token
        )
        {
            var verifyToken = _configuration["Facebook:WebhookVerifyToken"];
            if (string.IsNullOrEmpty(verifyToken))
            {
                _logger.LogError("Facebook webhook verify token is not configured");
                return Problem("Webhook verification is not properly configured");
            }

            if (hub_mode == "subscribe" && hub_verify_token == verifyToken)
            {
                _logger.LogInformation("Webhook verified successfully");
                return Ok(hub_challenge);
            }

            _logger.LogWarning(
                "Failed webhook verification attempt with token: {Token}",
                hub_verify_token
            );
            return Unauthorized();
        }

        // message received

        [HttpPost("webhook")]
        public async Task<IActionResult> HandleWebhook([FromBody] FacebookWebhookDto webhookData)
        {
            try
            {
                if (webhookData.Object != "page")
                {
                    _logger.LogWarning(
                        "Received webhook for unsupported object type: {Type}",
                        webhookData.Object
                    );
                    return BadRequest("Unsupported webhook object type");
                }

                // Use the command handler to process the webhook
                var command = new FacebookWebhookCommand { WebhookData = webhookData };
                var result = await _mediator.Send(command);

                if (!result.IsSuccess)
                {
                    _logger.LogError("Error processing webhook: {Message}", result.Message);
                    return Problem(result.Message);
                }

                return Ok("Webhook processed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook");
                return Problem("Error processing webhook");
            }
        }

        // setup greeting text
        [HttpPost("setup-greeting-text")]
        // create command to setup greeting text
        public async Task<IActionResult> SetupGreetingText(
            [FromBody] SetupGreetingTextCommand command
        )
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPost("setup-button")]
        public async Task<IActionResult> SetupButton([FromBody] SetupButtonCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPost("setup-persistent-menu")]
        public async Task<IActionResult> SetupPersistentMenu(
            [FromBody] SetupPersistentMenuCommand command
        )
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPost("send-custom-message")]
        public async Task<IActionResult> SendCustomMessage(
            [FromBody] SendCustomMessageCommand command
        )
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
    }
}
