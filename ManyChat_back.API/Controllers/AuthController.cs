using System.Net.Mail;
using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace ManyChat_back.API.Controllers
{
    public class AuthController : BaseController
    {
        private readonly IMediator _mediator;
        private ILogger<AuthController> _logger;
        private readonly FrontEndData _frontEndData;

        public AuthController(
            IMediator mediator,
            ILogger<AuthController> logger,
            IOptions<FrontEndData> frontEndData
        )
        {
            _mediator = mediator;
            _logger = logger;
            _frontEndData = frontEndData.Value;
        }

        // register
        [HttpPost("register")]
        public async Task<ActionResult<ResponseDto>> Register([FromBody] CreateUserCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(
                    new ResponseDto
                    {
                        Message = result.Message ?? "Registration failed",
                        IsSuccess = false,
                        StatusCode = 400,
                    }
                );
            }

            return Ok(
                new ResponseDto
                {
                    Message = "Registration successful",
                    IsSuccess = true,
                    StatusCode = 200,
                }
            );
        }

        [HttpGet("login-facebook")]
        public IActionResult LoginFacebook([FromQuery] string returnUrl = "/")
        {
            var props = new AuthenticationProperties
            {
                RedirectUri = Url.Action("FacebookCallback", new { returnUrl }),

            };
            _logger.LogInformation("Redirect URI generated: " + Url.Action("FacebookCallback", new { returnUrl }));

            // توجيه المستخدم إلى صفحة فيسبوك
            return Challenge(props, "Facebook");
        }

        [HttpGet("facebook-callback")]
        public async Task<IActionResult> FacebookCallback([FromQuery] string returnUrl = "/")
        {
            var result = await HttpContext.AuthenticateAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            if (!result.Succeeded || result.Principal == null)
            {
                _logger.LogError("Failed to login with Facebook");

                return Redirect(
                    $"{_frontEndData.Url}{_frontEndData.ErrorPage}?error=Failed to login with Facebook"
                );
            }

            foreach (var claim in result.Principal.Claims)
            {
                _logger.LogInformation(
                    "CLAIM TYPE: {Type} - VALUE: {Value}",
                    claim.Type,
                    claim.Value
                );
            }

            var user = result.Principal;
            var accessToken = result.Properties.GetTokenValue("access_token");

            var facebookId = user.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;
            var name = user.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;

            var email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

            // check if email not return throw exception
            if (string.IsNullOrEmpty(email))
            {
                return Redirect(
                    $"{_frontEndData.Url}{_frontEndData.ErrorPage}?error=Facebook email not found or not returned please try again with facebook id "
                );
            }

            var facebookCallbackResult = await _mediator.Send(
                new FacebookCallbackCommand(email, accessToken, facebookId, name)
            );

            if (!facebookCallbackResult.IsSuccess)
            {
                return StatusCode(facebookCallbackResult.StatusCode, facebookCallbackResult);
            }

            if (!facebookCallbackResult.IsSuccess)
            {
                // redirect to error page
                return Redirect(
                    $"{_frontEndData.Url}{_frontEndData.ErrorPage}?error={facebookCallbackResult.Message}"
                );
            }
            // return login data in cookie
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.UtcNow.AddHours(2),
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.Strict,
            };

            Response.Cookies.Append(
                "authModel",
                JsonConvert.SerializeObject(
                    new
                    {
                        // add all data from facebookCallbackResult.Data to cookie  with small names
                        token = facebookCallbackResult.Data!.Token,
                        refrashToken = facebookCallbackResult.Data!.RefrashToken,
                        userId = facebookCallbackResult.Data!.UserId,
                        email = facebookCallbackResult.Data!.Email,
                        fullName = facebookCallbackResult.Data!.FullName,
                        roles = facebookCallbackResult.Data!.Roles,
                        isSuccess = facebookCallbackResult.IsSuccess,
                        message = facebookCallbackResult.Message,

                        //AcessTokenExpiresOn
                        acessTokenExpiresOn = facebookCallbackResult.Data!.AcessTokenExpiresOn,
                        username = facebookCallbackResult.Data!.Username,
                        refreshTokenExpiresOn = facebookCallbackResult.Data!.RefreshTokenExpiresOn,
                    }
                ),
                cookieOptions
            );

            return Redirect(
                $"{_frontEndData.Url}{_frontEndData.LoginPage}?success=Login with Facebook successful"
            );
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthModel>> Login([FromBody] LoginCommand command)
        {
            _logger.LogInformation("Login attempt for email: {Email}", command.Email);
            var response = await _mediator.Send(command);

            if (!response.IsSuccess)
            {
                return BadRequest(
                    new ResponseDto
                    {
                        Message = response.Message ?? "Login failed",
                        IsSuccess = false,
                        StatusCode = 400,
                    }
                );
            }
            return Ok(
                new ResponseDto<AuthModel>
                {
                    Message = "Login successful",
                    IsSuccess = true,
                    StatusCode = 200,
                    Data = response,
                }
            );
        }

        // send forget password
        [HttpPost("send-forgot-password")]
        public async Task<ActionResult<ResponseDto>> ForgotPassword(
            [FromBody] ForgotPasswordCommand command
        )
        {
            var result = await _mediator.Send(command);

            return Ok(
                new ResponseDto
                {
                    Message =
                        result.Message
                        ?? "If the email is registered, a password reset link will be sent.",
                    IsSuccess = true,
                    StatusCode = 200,
                }
            );
        }

        [HttpPost("forget-password")]
        public async Task<ActionResult<ResponseDto>> ResetPassword(
            [FromBody] ResetPasswordCommand command
        )
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(
                    new ResponseDto
                    {
                        Message = result.Message ?? "Password reset failed",
                        IsSuccess = false,
                        StatusCode = 400,
                    }
                );
            }
            return Ok(
                new ResponseDto
                {
                    Message = "Password reset successful",
                    IsSuccess = true,
                    StatusCode = 200,
                }
            );
        }

        [HttpGet("confirm-email/{email}/{token}")]
        public async Task<ActionResult<ResponseDto>> ConfirmEmail(string email, string token)
        {
            var result = await _mediator.Send(new ConfirmEmailCommand(email, token));
            if (!result.IsSuccess)
            {
                return BadRequest(
                    new ResponseDto
                    {
                        Message = result.Message ?? "Email confirmation failed",
                        IsSuccess = false,
                        StatusCode = 400,
                    }
                );
            }
            return Ok(
                new ResponseDto
                {
                    Message = "Email confirmed successfully",
                    IsSuccess = true,
                    StatusCode = 200,
                }
            );
        }

        // resend confirm email
        [HttpGet("resend-confirm-email/{email}")]
        public async Task<ActionResult<ResponseDto>> ResendConfirmEmail(string email)
        {
            // validation on email
            if (string.IsNullOrEmpty(email) || MailAddress.TryCreate(email, out _) == false)
            {
                return BadRequest(
                    new ResponseDto
                    {
                        Message = "Email is required and must be a valid email address",
                        IsSuccess = false,
                        StatusCode = 400,
                    }
                );
            }

            var result = await _mediator.Send(new ResendConfirmEmailCommand { Email = email });
            if (!result.IsSuccess)
            {
                return BadRequest(
                    new ResponseDto
                    {
                        Message = result.Message ?? "Email confirmation failed",
                        IsSuccess = false,
                        StatusCode = 400,
                    }
                );
            }
            return Ok(
                new ResponseDto
                {
                    Message = "Email confirmed successfully",
                    IsSuccess = true,
                    StatusCode = 200,
                }
            );
        }
    }
}
