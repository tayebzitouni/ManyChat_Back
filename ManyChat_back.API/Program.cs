using FluentValidation.AspNetCore;
using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Mappers;
using ManyChat_back.Core.Entities;
using ManyChat_back.InfraStructre.Data.Contexts;
using ManyChat_back.InfraStructre.Data.Repositories;
using ManyChat_back.InfraStructre.Data.SeedingData;
using ManyChat_back.InfraStructre.Data.UnitofWork;
using ManyChat_back.InfraStructre.Services.EmailService;
using ManyChat_back.InfraStructre.Services.FaceBookService;
using ManyChat_back.InfraStructre.Services.RedisServices;
using ManyChat_back.InfraStructre.Settings;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Reflection;

namespace ManyChat_back.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            // Add SignalR
            builder.Services.AddSignalR();




            #region swagger
            builder.Services.AddSwaggerGen(options =>
            {
                //options.
                options.SwaggerDoc(
                    "v1",
                    new Microsoft.OpenApi.Models.OpenApiInfo
                    {
                        Title = "ManyChat API",
                        Version = "v1",
                        Description = "An ASP.NET Core Web API for managing ManyChat items",
                        TermsOfService = new Uri("https://example.com/terms"),
                        Contact = new Microsoft.OpenApi.Models.OpenApiContact
                        {
                            Name = "Abdullah Ali && Tayeb Zitouni",
                        },
                    }
                );
                options.AddSignalRSwaggerGen();
            });

            #endregion


            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            #region database connection

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    connectionString,
                    options =>
                    {
                        options.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                    }
                )
            );
            builder
                .Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();


            // Add Redis Connection
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configuration =
                    builder.Configuration.GetConnectionString("RedisConnection") ??
                    "localhost:6379";
                return ConnectionMultiplexer.Connect(configuration);
            });



            #endregion
            #region JWt Authentication

            builder
                .Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters =
                        new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = builder.Configuration["JwtSetting:Issuer"],
                            ValidAudience = builder.Configuration["JwtSetting:Audience"],
                            IssuerSigningKey =
                                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                                    System.Text.Encoding.UTF8.GetBytes(
                                        builder.Configuration["JwtSetting:Key"]
                                    )
                                ),
                            ClockSkew = TimeSpan.Zero,
                        };
                });

            #endregion

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });


            #region   Dependency Injection
            builder.Services.AddFluentValidationAutoValidation();

            builder.Services.AddScoped<IUnitOfWork, UnitofWork>();
            builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            builder.Services.AddScoped<IAuthRepository, AuthRepository>();
            builder.Services.AddScoped<IEmailService>(options =>
            {
                // get options
                var optionsMonitor = options.GetRequiredService<IOptions<MailSetting>>();
                var env = builder.Environment;
                var contentRootPath = env.ContentRootPath;
                var webRootPath = env.WebRootPath ?? Path.Combine(contentRootPath, "wwwroot");
                var logger = options.GetRequiredService<ILogger<MailService>>();
                return new MailService(optionsMonitor, logger, webRootPath);
            });
            builder.Services.AddScoped<DataSeeder>();
            builder.Services.AddAutoMapper(typeof(MappingApplication));
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssemblies(
                    Assembly.GetExecutingAssembly(),
                    Assembly.GetAssembly(typeof(LoginCommand))
                )
            );

            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            });
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IFaceBookService, FaceBookService>();
            builder.Services.AddScoped<
                IMessagingHub,
                ManyChat_back.API.Services.MessagingHubService
            >();
            builder.Services.AddScoped(typeof(IRedisService<>), typeof(RedisService<>));

            #endregion
            #region  settings
            builder.Services.Configure<MailSetting>(
                builder.Configuration.GetSection("MailSettings")
            );
            builder.Services.Configure<JwtSetting>(builder.Configuration.GetSection("JwtSetting"));
            builder.Services.Configure<AdminData>(
                builder.Configuration.GetSection("AdminSettings")
            );
            builder.Services.Configure<FrontEndData>(builder.Configuration.GetSection("FrontEnd"));

            #endregion

            var fbOptions = builder.Configuration.GetSection("Authentication:Facebook");

            builder
                .Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = FacebookDefaults.AuthenticationScheme;
                })
                .AddCookie()
                .AddFacebook(options =>
                {
                    options.AppId = fbOptions["AppId"]; // ضع AppId من إعدادات فيسبوك
                    options.AppSecret = fbOptions["AppSecret"]; // ضع AppSecret من إعدادات فيسبوك
                    options.CallbackPath = "/api/Auth/FacebookCallback"; // نفس مسار الكول باك اللي في الكنترولر
                    options.SaveTokens = true; // ضروري حتى يحتفظ بالتوكن داخل النتيجة

                    options.Scope.Add("email");
                    options.Scope.Add("public_profile");
                    // options.Scope.Add("user_phone_number");
                    //options.Scope.Add("user_birthday");
                    //options.Scope.Add("user_gender");
                    //options.Scope.Add("user_location");

                    //options.Scope.Add("pages_show_list");
                    //options.Scope.Add("pages_read_engagement");
                    //options.Scope.Add("pages_manage_metadata");

                    options.Scope.Add("pages_show_list");
                    options.Scope.Add("pages_read_engagement");
                    options.Scope.Add("pages_manage_posts");
                    options.Scope.Add("pages_messaging");
                    options.Scope.Add("pages_manage_metadata");

                    // اطلب البيانات اللي تحتاجها من حساب فيسبوك
                    options.Fields.Add("id");
                    options.Fields.Add("email");
                    options.Fields.Add("name");
                    // options.Fields.Add("verified");
                    // options.Fields.Add("account_type");

                    // options.Fields.Add("first_name");
                    // options.Fields.Add("last_name");
                    // options.Fields.Add("picture");
                    // options.Fields.Add("gender");
                    // options.Fields.Add("birthday");
                    // options.Fields.Add("location");

               

            //    options.ClaimActions.MapJsonKey("facebook_id", "id");
            //    options.ClaimActions.MapJsonKey("picture", "picture.data.url");
            //    options.ClaimActions.MapJsonKey("first_name", "first_name");
            //    options.ClaimActions.MapJsonKey("last_name", "last_name");
            //    options.ClaimActions.MapJsonKey("gender", "gender");
            //    options.ClaimActions.MapJsonKey("birthday", "birthday");
            //    options.ClaimActions.MapJsonKey("location", "location.name");
            //});

                    // ✅ Optional: handle extra claims
                    options.ClaimActions.MapJsonKey("facebook_id", "id");
                    options.ClaimActions.MapJsonKey("picture", "picture.data.url");
                    options.ClaimActions.MapJsonKey("email", "email");
                    options.ClaimActions.MapJsonKey("first_name", "first_name");
                    options.ClaimActions.MapJsonKey("last_name", "last_name");
                    options.ClaimActions.MapJsonKey("gender", "gender");
                    options.ClaimActions.MapJsonKey("birthday", "birthday");
                    options.ClaimActions.MapJsonKey("location", "location.name");
                });
            builder.Services.AddHttpClient();

            builder.Services.AddDistributedMemoryCache(); // لتخزين الجلسات مؤقتًا
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(60); // مدة صلاحية الجلسة
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddHttpClient(); // For .NET 6/7 minimal API
            builder.Services.AddHostedService<ScheduledPostPublisher>();

            builder.Services.AddScoped<FaceBookService>();

            builder.Services.AddScoped<IBroadcastService, BroadcastService>();
            builder.Services.AddScoped<IFaceBookService, FaceBookService>();
           
            

            builder.Services.AddHostedService<BroadcastScheduler>();
            builder.Services.AddHttpClient<FaceBookService>();



            var app = builder.Build();
            app.UseCors("AllowAll");

           



            #region seeding data


            using (var scope = app.Services.CreateScope())
            {
                if (
                    await scope
                        .ServiceProvider.GetRequiredService<ApplicationDbContext>()
                        .Database.CanConnectAsync()
                )
                {
                    using var scoped = app.Services.CreateScope();
                    var seeder = scoped.ServiceProvider.GetRequiredService<DataSeeder>();
                    await seeder.SeedAllData();
                }
            }

            // using (var scope = app.Services.CreateScope())
            // {
            //     var services = scope.ServiceProvider;
            //     try
            //     {
            //         var dbContext = services.GetRequiredService<ApplicationDbContext>();
            //         await dbContext.Database.MigrateAsync();
            //     }
            //     catch (Exception ex)
            //     {
            //         var logger = services.GetRequiredService<ILogger<Program>>();
            //         logger.LogError(ex, " An error occurred while migrating the database.");
            //     }
            // }
            #endregion

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            // ترتيب صحيح للـ middleware
            // ترتيب صحيح للـ middleware
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting(); // ✅ ضروري جدًا لتفعيل التوجيه إلى الكنترولر
            app.UseSession();

            app.UseAuthentication(); // ✅ لازم قبل Authorization
            app.UseAuthorization();

            app.MapControllers(); // ✅ بعدها يتم تفعيل الـ endpoints

            // Map SignalR Hub
            app.MapHub<ManyChat_back.API.hubs.MessagingHub>("/messagingHub");

            app.Run();
        }
    }
}
