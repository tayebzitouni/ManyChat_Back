using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using ManyChat_back.InfraStructre.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ManyChat_back.InfraStructre.Data.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private UserManager<ApplicationUser> _userManager { get; }
        private SignInManager<ApplicationUser> _signInManager { get; }
        public IUnitOfWork unitOfWork { get; }
        private JwtSetting _jwtSetting { get; }
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public AuthRepository(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IOptions<JwtSetting> options,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration
        )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSetting = options.Value;
            this.unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        public async Task<IdentityResult> CreateUserAsync(
            ApplicationUser user,
            string password,
            string Role
        )
        {
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User is null" });

            var userExist = await _userManager.FindByEmailAsync(user.Email ?? "");
            var checkphone = _userManager.Users.FirstOrDefault(e =>
                e.PhoneNumber == user.PhoneNumber
            );
            if (userExist != null)
                return IdentityResult.Failed(
                    new IdentityError { Description = "Email Areadey Exist" }
                );

            if (checkphone != null)
                return IdentityResult.Failed(
                    new IdentityError { Description = "phone Aready Exist" }
                );
            Console.WriteLine($"user id {user.Id}");

            // create user
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                // add role
                await _userManager.AddToRoleAsync(user, Role);
            }

            return result;
        }

        public async Task<AuthModel> LoginAsync(LoginDto loginDto)
        {
            var authModel = new AuthModel();

            authModel.IsSuccess = false;
            var user = await unitOfWork.Users.GetItemWithExs(
                e => e.Email == loginDto.Email,
                new string[] { "RefreshToken" }
            );

            if (
                user == null
                || !await _userManager.CheckPasswordAsync(user, loginDto.Password)
                || user.IsDeleted == true
            )
            {
                authModel.Message = "Invalid Email Or Password";
                return authModel;
            }
            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                authModel.Message = "Please Confrim Email";
                return authModel;
            }

            var AuthModel = await LoginMethode(user);
            if (!AuthModel.IsSuccess)
            {
                authModel.Message = AuthModel.Message;
                return authModel;
            }
            authModel = AuthModel;

            return authModel;
        }

        public async Task<AuthModel> LoginWithGoogle(ApplicationUser user)
        {
            var authModel = new AuthModel();
            if (user == null || user.IsDeleted == true)
            {
                authModel.Message = "Invalid Email Or Password";
                return authModel;
            }

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                authModel.Message = "Please Confrim Email";
                return authModel;
            }

            return await LoginMethode(user);
        }

        private async Task<AuthModel> LoginMethode(ApplicationUser user)
        {
            var authModel = new AuthModel();

            var roles = await _userManager.GetRolesAsync(user);
            if (roles == null || roles.Count == 0)
            {
                authModel.Message = "User Not Have Any Role";
                return authModel;
            }
            if (user.RefreshToken != null)
            {
                var refreachtoken = await unitOfWork.RefreshTokens.GetItemWithExs(e =>
                    e.UserId == user.Id
                );
                if (refreachtoken.IsActive)
                {
                    authModel.RefrashToken = refreachtoken.Token;
                    authModel.RefreshTokenExpiresOn = refreachtoken.ExpiredOn;
                }
                else
                {
                    var resultdelete = unitOfWork.RefreshTokens.DeleteItem(refreachtoken);
                    if (!resultdelete.IsSuccess)
                    {
                        authModel.Message = "Error In Delete Refresh Token";

                        return authModel;
                    }
                    unitOfWork.SaveChanges();
                    var newRefreashToken = await CreateRefreashToken(user.Id);
                    user.RefreshToken = newRefreashToken;
                    await _userManager.UpdateAsync(user);
                    authModel.RefrashToken = newRefreashToken.Token;
                    authModel.RefreshTokenExpiresOn = newRefreashToken.ExpiredOn;
                }
            }
            else
            {
                Console.WriteLine("Create New Refresh Token");
                var newFirstRefreshToken = await CreateRefreashToken(user.Id);
                user.RefreshToken = newFirstRefreshToken;
                authModel.RefreshTokenExpiresOn = newFirstRefreshToken.ExpiredOn;
                authModel.RefrashToken = newFirstRefreshToken.Token;
                await _userManager.UpdateAsync(user);
            }

            user.LastActiveDate = DateTime.UtcNow;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                authModel.Message = "error occured";
                return authModel;
            }
            authModel.IsSuccess = true;
            authModel.Username = user.UserName;

            authModel.IsAuthenticated = true;
            authModel.Email = user.Email;
            authModel.FullName = user.FullName;
            authModel.Roles = roles.ToList();
            authModel.Token = await CreateJWtToken(user);
            authModel.AcessTokenExpiresOn = DateTime
                .UtcNow.AddMinutes(_jwtSetting.AccessTokenExpiredOnMinutes)
                .ToLocalTime();
            authModel.RefreshTokenExpiresOn = DateTime
                .UtcNow.AddHours(_jwtSetting.RefreshTokenExpiredOnHours)
                .ToLocalTime();
            authModel.UserId = user.Id;

            return authModel;
        }

        public async Task<bool> CheckRoleAccess(string roleName, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return false;

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                Console.WriteLine(role);
            }
            if (roles.Contains(roleName))
                return true;
            else
                return false;
        }

        public async Task<string> CreateJWtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);

            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var clientType = _httpContextAccessor
                .HttpContext?.Request.Headers["X-Client-Type"]
                .ToString();

            Console.WriteLine($"clientType {clientType}");

            var claims = new[]
            {
                new Claim("UserName", user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim("UserId", user.Id),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim("client", clientType ?? "Not Known"),
            }
                .Union(userClaims)
                .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSetting.Key)
            );

            var signingCredentials = new SigningCredentials(
                symmetricSecurityKey,
                SecurityAlgorithms.HmacSha256
            );

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSetting.Issuer,
                audience: _jwtSetting.Audience,
                claims: claims,
                expires: DateTime
                    .UtcNow.AddMinutes(_jwtSetting.AccessTokenExpiredOnMinutes)
                    .ToLocalTime(),
                signingCredentials: signingCredentials
            );

            var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            return token;
        }

        public async Task<RefreshToken> CreateRefreashToken(string userId)
        {
            // First, delete any existing refresh tokens for this user
            var existingToken = await unitOfWork.RefreshTokens.GetItemWithExs(e => e.UserId == userId);
            if (existingToken != null)
            {
                unitOfWork.RefreshTokens.DeleteItem(existingToken);
                await unitOfWork.SaveChangesAsync();
            }

            var refreachToken = new RefreshToken();
            var rendonNumbers = new byte[32];
            var genrator = RandomNumberGenerator.Create();
            genrator.GetBytes(rendonNumbers);

            refreachToken.Token = Convert.ToBase64String(rendonNumbers);

            refreachToken.CreatedOn = DateTime.Now;
            refreachToken.ExpiredOn = DateTime
                .UtcNow.AddHours(_jwtSetting.RefreshTokenExpiredOnHours)
                .ToLocalTime();
            refreachToken.UserId = userId;

            // genrate token and adding in database
            var result = await unitOfWork.RefreshTokens.CreateItemAsync(refreachToken);

            await unitOfWork.SaveChangesAsync();

            return refreachToken;
        }

        public async Task<StatusOperation> ConfirmEmail(string email, string token)
        {
            var user = await _userManager.FindByEmailAsync(email);
            var result = new StatusOperation();

            if (user == null)
            {
                result.IsSuccess = false;
                result.Message = "User Not Found";
                return result;
            }

            if (user.EmailConfirmed)
            {
                result.IsSuccess = false;
                result.Message = "User Aready Confirmed";
                return result;
            }

            var resultConfirm = await _userManager.ConfirmEmailAsync(user, token);

            if (resultConfirm.Succeeded)
            {
                result.IsSuccess = true;
                result.Message = "Email Confirmed";
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Message = string.Join(" ", resultConfirm.Errors.Select(e => e.Description));

                return result;
            }
        }

        public async Task<string> GenrateTokenConfirmEmail(ApplicationUser user)
        {
            if (user == null)
                return "";

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            return token;
        }

        public async Task<StatusOperation> ResetPassword(
            ApplicationUser user,
            string token,
            string newPassword
        )
        {
            var statusoperation = new StatusOperation();

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
            {
                statusoperation.IsSuccess = false;
                statusoperation.Message = string.Join(
                    " ",
                    result.Errors.Select(e => e.Description)
                );
                return statusoperation;
            }

            statusoperation.IsSuccess = true;
            statusoperation.Message = "Password Reset Success";
            return statusoperation;
        }

        public async Task<StatusOperation> ChangePassword(
            ApplicationUser user,
            string oldPassword,
            string newPassword
        )
        {
            var statusoperation = new StatusOperation();

            if (user == null)
            {
                statusoperation.IsSuccess = false;
                statusoperation.Message = "User Not Found";
                return statusoperation;
            }
            var result = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
            if (!result.Succeeded)
            {
                statusoperation.IsSuccess = false;
                statusoperation.Message = string.Join(
                    " ",
                    result.Errors.Select(e => e.Description)
                );
                return statusoperation;
            }
            statusoperation.IsSuccess = true;
            statusoperation.Message = "Password Changed Success";
            return statusoperation;
        }

        public async Task<string> GenrateTokenResetPassword(ApplicationUser user)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            return token;
        }

        public async Task<AuthModel> RefreashToken(string refreshToken)
        {
            var authModeel = new AuthModel();

            var oldRefreshtoken = await unitOfWork.RefreshTokens.GetItemWithExs(e =>
                e.Token == refreshToken
            );

            if (oldRefreshtoken == null || !oldRefreshtoken.IsActive)
            {
                authModeel.Message = oldRefreshtoken == null ? "Invalid Token" : "Invalid Token!";
                return authModeel;
            }

            // get user to token

            var user = _userManager.Users.FirstOrDefault(e => e.Id == oldRefreshtoken.UserId);

            if (user == null)
            {
                authModeel.Message = "Token Don't have any user";
                return authModeel;
            }

            // create new token
            authModeel.Token = await CreateJWtToken(user);

            //invoke refresh token and delete
            oldRefreshtoken.RevokedOn = DateTime.Now;

            var resultDeleted = unitOfWork.RefreshTokens.DeleteItem(oldRefreshtoken);

            // create new token and refresh token
            var newRefreshToken = await CreateRefreashToken(user.Id);
            //update user
            user.RefreshToken = newRefreshToken;

            await _userManager.UpdateAsync(user);

            // implemnation to authModel
            authModeel.AcessTokenExpiresOn = DateTime
                .UtcNow.AddMinutes(_jwtSetting.AccessTokenExpiredOnMinutes)
                .ToLocalTime();
            authModeel.RefreshTokenExpiresOn = DateTime
                .UtcNow.AddHours(_jwtSetting.RefreshTokenExpiredOnHours)
                .ToLocalTime();
            authModeel.Roles = [.. (await _userManager.GetRolesAsync(user))];
            authModeel.Email = user.Email ?? "Email Is NUll";
            authModeel.IsAuthenticated = true;
            authModeel.RefrashToken = newRefreshToken.Token;
            authModeel.UserId = user.Id;
            return authModeel;
        }

        public async Task<StatusOperation> DeleteUserAsync(string userid)
        {
            var statusoperation = new StatusOperation();

            var user = await unitOfWork.Users.GetItemWithExs(e => e.Id == userid);

            if (user == null)
            {
                statusoperation.IsSuccess = false;
                statusoperation.Message = "User Not Found";
                return statusoperation;
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                statusoperation.IsSuccess = false;
                statusoperation.Message = string.Join(
                    " ",
                    result.Errors.Select(e => e.Description)
                );
                return statusoperation;
            }
            statusoperation.IsSuccess = true;
            statusoperation.Message = "User Deleted Success";
            return statusoperation;
        }

        public async Task<List<ApplicationUser>> GetUesrsWithRole(string roleName)
        {
            var users = await _userManager.GetUsersInRoleAsync(roleName);
            return users.ToList();
        }

        public async Task<AuthModel> LoginAsyncWithFacebook(ApplicationUser user)
        {
            var authModel = new AuthModel();
            if (user == null || user.IsDeleted == true)
            {
                authModel.Message = "Invalid Email Or Password";
                return authModel;
            }
            return await LoginMethode(user);
        }

        // public async Task<string> GetLogTokenFromFacebook(string accessToken)
        // {
        //     //             GET https://graph.facebook.com/oauth/access_token?
        //     //   grant_type=fb_exchange_token&
        //     //   client_id=<APP_ID>&
        //     //   client_secret=<APP_SECRET>&
        //     //   fb_exchange_token=<SHORT_LIVED_TOKEN>
        //     var url =
        //         $"https://graph.facebook.com/oauth/access_token?grant_type=fb_exchange_token&client_id={_configuration["Authentication:Facebook:AppId"]}&client_secret={_configuration["Authentication:Facebook:AppSecret"]}&fb_exchange_token={accessToken}";

        //     var response = await _httpClient.GetAsync(url);
        // }
    }
}
