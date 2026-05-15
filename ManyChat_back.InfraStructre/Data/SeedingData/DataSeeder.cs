using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Mail;

namespace ManyChat_back.InfraStructre.Data.SeedingData
{
    public class DataSeeder
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IAuthRepository _authRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private IOptions<AdminData> options { get; set; }
        private ILogger<DataSeeder> _logger { get; set; }

        public DataSeeder(
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            IAuthRepository authRepository,
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IOptions<AdminData> options,
            ILogger<DataSeeder> logger
        )
        {
            _roleManager = roleManager;
            _configuration = configuration;
            _authRepository = authRepository;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            this.options = options;
            _logger = logger;
        }

        public static async Task SeedRoles(
            RoleManager<IdentityRole> _roleManager,
            IConfiguration configuration
        )
        {
            var roles = configuration.GetSection("Roles").Get<List<string>>();

            if (roles != null && roles.Any())
            {
                foreach (var role in roles)
                {
                    if (!_roleManager.RoleExistsAsync(role).Result)
                    {
                        var newRole = new IdentityRole
                        {
                            Name = role,
                            NormalizedName = role.ToUpper(),
                            ConcurrencyStamp = Guid.NewGuid().ToString(),
                        };
                        await _roleManager.CreateAsync(newRole);
                    }
                }
            }
        }

        public static async Task SeedAdminInfo(
            IUnitOfWork unitOfWork,
            IAuthRepository authRepository,
            IOptions<AdminData> options
        )
        {
            var admindata = options.Value;

            var existingUser = await unitOfWork.Users.GetItemWithExs(e =>
                e.Email == admindata.Email
            );

            if (existingUser == null)
            {
                var user = new ApplicationUser()
                {
                    Email = admindata.Email,
                    FullName = $"{admindata.FirstName} {admindata.LastName}",
                    PhoneNumber = admindata.Phone,
                    UserName = new MailAddress(admindata.Email).User,
                    CreatedAt = DateTime.UtcNow,
                    TypeUser = Core.Types.AllEnums.TypeUser.Admin,
                    LastActiveDate = DateTime.UtcNow,
                };

                var result = await authRepository.CreateUserAsync(
                    user,
                    admindata.Password,
                    "Admin"
                );

                if (result.Succeeded)
                {
                    await unitOfWork.SaveChangesAsync();
                }
                else
                {
                    throw new Exception(
                        $"Failed to register admin: {string.Join(", ", result.Errors.Select(e => e.Description))}"
                    );
                }
            }
        }

        public async Task SeedAllData()
        {
            await DataSeeder.SeedRoles(_roleManager, _configuration);

            await DataSeeder.SeedAdminInfo(_unitOfWork, _authRepository, options);
        }
    }
}
