using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SmartHome.Common;
using SmartHome.Identity.REST.Security;
using SmartHome.Infrastructure;
using SmartHome.Infrastructure.Models;
using SmartHome.REST.Controllers;

var builder = WebApplication.CreateBuilder(args);
var dataDirectory = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, ".."));
var connectionString = builder.Configuration.GetConnectionString("SmartHome")
    ?? new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(dataDirectory, "SmartHome.Lab5.db"),
        ForeignKeys = true
    }.ToString();

builder.Services.AddDbContext<SmartHomeContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(EfCrudService<>));
builder.Services.AddControllers(options => options.Conventions.Add(new Lab5AuthorizationConvention()))
    .AddApplicationPart(typeof(RoomsController).Assembly);
builder.Services.AddProblemDetails();
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 10;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SmartHomeContext>()
    .AddClaimsPrincipalFactory<Lab5ClaimsPrincipalFactory>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = IdentityConstants.BearerScheme;
    options.DefaultChallengeScheme = IdentityConstants.BearerScheme;
    options.DefaultForbidScheme = IdentityConstants.BearerScheme;
});
builder.Services.Configure<BearerTokenOptions>(IdentityConstants.BearerScheme, options =>
{
    options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
    options.RefreshTokenExpiration = TimeSpan.FromDays(1);
    options.Events.OnMessageReceived = BearerSecurityStampValidation.ValidateAsync;
});
builder.Services.AddScoped<IClaimsTransformation, CurrentUserClaimsTransformation>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDataProtection()
    .SetApplicationName("SmartHome.Lab5")
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(dataDirectory, ".keys")));
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SmartHome Lab5 Identity API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Access token returned by /auth/login?useCookies=false"
    });
    options.OperationFilter<BearerSecurityOperationFilter>();
});

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SmartHomeContext>();
    await context.Database.MigrateAsync();
    await IdentityBootstrap.InitializeAsync(scope.ServiceProvider, builder.Configuration);
}

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapGroup("/auth").MapIdentityApi<ApplicationUser>();
app.MapControllers();
app.Run();
