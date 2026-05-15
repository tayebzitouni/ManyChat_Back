using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace ManyChat_back.Application.Common.IRepositories
{
    public interface IAuthRepository
    {
        Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password, string Role);

        Task<AuthModel> LoginAsync(LoginDto loginDto);
        Task<AuthModel> LoginAsyncWithFacebook(ApplicationUser user);

        Task<string> CreateJWtToken(ApplicationUser user);

        Task<RefreshToken> CreateRefreashToken(string UserId);

        Task<StatusOperation> ConfirmEmail(string email, string token);

        Task<string> GenrateTokenConfirmEmail(ApplicationUser user);

        Task<StatusOperation> ResetPassword(ApplicationUser user, string token, string newPassword);

        Task<string> GenrateTokenResetPassword(ApplicationUser user);

        Task<StatusOperation> ChangePassword(
            ApplicationUser user,
            string oldPassword,
            string newPassword
        );

        Task<AuthModel> RefreashToken(string refreshToken);

        Task<StatusOperation> DeleteUserAsync(string userid);

        Task<List<ApplicationUser>> GetUesrsWithRole(string roleName);

        Task<bool> CheckRoleAccess(string roleName, string userId);

        Task<AuthModel> LoginWithGoogle(ApplicationUser user);
        // Task<string> GetLogTokenFromFacebook(string accessToken);
    }
}
