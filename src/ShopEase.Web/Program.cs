using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using ShopEase.Application.DTOs.Mappings;
using ShopEase.Application.Interfaces;
using ShopEase.Application.Interfaces.Strategies;
using ShopEase.Application.Services;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Authentication;
using ShopEase.Infrastructure.Data;
using ShopEase.Infrastructure.ExternalServices.Email;
using ShopEase.Infrastructure.ExternalServices.Image;
using ShopEase.Infrastructure.ExternalServices.Image.Settings;
using ShopEase.Infrastructure.ExternalServices.Payment;
using ShopEase.Infrastructure.ExternalServices.Payment.PaymentStrategies;
using ShopEase.Infrastructure.Filters;
using ShopEase.Infrastructure.Identity;
using ShopEase.Infrastructure.Repositories;
using System.Text;
using System.Threading.RateLimiting;

namespace ShopEase.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.SetMinimumLevel(LogLevel.Debug);
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();


            #region Register DbContext
            // Register the interceptor first
            builder.Services.AddScoped<QueryTimingInterceptor>();

            builder.Services.AddDbContext<ShopEaseDbContext>((serviceProvider, options) =>
            {
                var interceptor = serviceProvider.GetRequiredService<QueryTimingInterceptor>();
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
                       .AddInterceptors(interceptor);
            });
            #endregion

            #region swagger

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "ShopEase API", Version = "v1" });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.OperationFilter<AuthResponsesOperationFilter>();
            });


            builder.Services.AddSwaggerGen(c =>
            {
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });

            #endregion








            #region add cors

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(corsBuilder =>
                  corsBuilder
               .AllowAnyMethod()
               .AllowAnyHeader()
               .WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? new[] { "http://localhost:3000" })
                );

                options.AddPolicy("Development", corsBuilder =>
                  corsBuilder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
                 );

                options.AddPolicy("Production", corsBuilder =>
                  corsBuilder
               .WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? new[] { "https://yourdomain.com" })
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials()
       );
            });
            #endregion


            #region Inject Repositories and Services

            // inject Product
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductApplicationService, ProductApplicationService>();
            // inject category
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICategoryApplicationService, CategoryApplicationService>();
            // inject Cart
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<ICartApplicationService, CartApplicationService>();
            // inject Current customer
            builder.Services.AddScoped<ICurrentCustomerRepository, CurrentCustomerRepository>();
            builder.Services.AddScoped<ICurrentCustomerService, CurrentCustomerService>();
            // inject User 
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            // Inject payment
            builder.Services.AddScoped<CashOnDeliveryStrategy>();
            builder.Services.AddScoped<StripePaymentStrategy>();
            builder.Services.AddScoped<PaymentProcessor>();
            builder.Services.AddScoped<IPaymentStrategy, CashOnDeliveryStrategy>();
            builder.Services.AddScoped<IPaymentStrategy, StripePaymentStrategy>();
            // inject customer preference
            builder.Services.AddScoped<ICustomerPreferenceService, CustomerPreferenceService>();
            builder.Services.AddScoped<ICustomerPreferenceRepository, CustomerPreferenceRepository>();
            // inject order
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IOrderService, OrderApplicationService>();
            // inject coupon
            builder.Services.AddScoped<ICouponRepository, CouponRepository>();
            //inject IUnitOfWork
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            // Email injection
            builder.Services.AddScoped<IEmailSender, EmailService>();
            // Inject payment 
            builder.Services.AddScoped<IStripePayment, StripePaymentService>();
            // inject review
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
            #endregion


            // hangfire
            builder.Services.AddHangfire(config =>
               config.UsePostgreSqlStorage(c =>
            c.UseNpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"))));
            builder.Services.AddHangfireServer();


            #region Auth


            builder.Services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
            builder.Services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
            // Authentication and Authorization
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddSingleton<IJwtProvider, JwtProvider>();

            builder.Services.AddOptions<JwtOptions>()
                        .BindConfiguration(JwtOptions.SectionName)
                        .ValidateDataAnnotations()
                        .ValidateOnStart();

            var jwtSettings = builder.Configuration
                                     .GetSection(JwtOptions.SectionName).Get<JwtOptions>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(o =>
            {
                o.SaveToken = true;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key!)),
                    ValidIssuer = jwtSettings?.Issuer,
                    ValidAudience = jwtSettings?.Audience,

                    RoleClaimType = "role"
                };
            });


            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.AccessDeniedPath = "/Auth/AccessDenied";
            });


            #endregion


            var licenseKey = builder.Configuration["AutoMapper:LicenseKey"];

            // Register Automapper with licence
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.LicenseKey = "";
            }, typeof(ProductMappingProfile));

            #region identity

            builder.Services
            .AddIdentity<ApplicationUser, ApplicationRole>()
            .AddEntityFrameworkStores<ShopEaseDbContext>()
            .AddDefaultTokenProviders();
            #endregion


            // cloudinary
            builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection(nameof(CloudinarySettings)));
            builder.Services.AddScoped<IImageUploader, CloudinaryImageUploader>();

            // mail setting

            builder.Services.Configure<MailSettings>(
             builder.Configuration.GetSection("MailSettings"));



            #region RateLimit
            builder.Services.AddRateLimiter(options =>
            {
                options.AddPolicy("LoginPolicy", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ip,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                options.AddPolicy("RegisterPolicy", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ip,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 3,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                options.AddPolicy("PasswordResetPolicy", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ip,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 3,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                options.AddPolicy("CheckoutPolicy", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ip,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 2,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });
            });

            #endregion


            // serilog
            builder.Host.UseSerilog((context, configuration) =>
              configuration.ReadFrom.Configuration(context.Configuration));

            // redis

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = builder.Configuration.GetConnectionString("Redis");
                options.InstanceName = "ShopEase_";
            });



            var app = builder.Build();

            app.UseRateLimiter();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseSerilogRequestLogging();

            app.UseRouting();

            app.UseCors();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseHangfireDashboard("/hangfire");


            app.MapControllers();


            //// Register Seed data
            //using (var scope = app.Services.CreateScope())
            //{
            //    var dbContext = scope.ServiceProvider.GetRequiredService<ShopEaseDbContext>();
            //    dbContext.Database.Migrate();
            //    await SeedData.InitializeAsync(dbContext);
            //}
            app.Run();
        }
    }
}
