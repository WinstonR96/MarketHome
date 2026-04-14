using MarketHome.Application.Services;
using MarketHome.Application.Services.Implements;
using MarketHome.Core;
using MarketHome.Core.Interfaces;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infraestructure;
using MarketHome.Infraestructure.Repositories;
using MarketHome.Services.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.OpenApi;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddCors();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swagger =>
{
    swagger.SwaggerDoc("v" + GetAssemblyVersionDosDig(), new OpenApiInfo
    {
        Title = Assembly.GetExecutingAssembly().GetName().Name,
        Version = "v" + GetAssemblyVersionDosDig()
    });
});

builder.Services.AddAutoMapper(c => c.AddProfile<MapperConfig>(), typeof(Program));
builder.Services.Configure<AppConfigAPI>(builder.Configuration.GetSection("AppConfigAPI"));
builder.Services.AddOptions();
builder.Services.AddDbContext<BdContext>();
AddScoped(builder.Services);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v" + GetAssemblyVersionDosDig() + "/swagger.json", Assembly.GetExecutingAssembly().GetName().Name + GetAssemblyVersionDosDig()));
}
// global cors policy
app.UseCors(x => x
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

string GetAssemblyVersionDosDig()
{
    var type = typeof(Assembly).Assembly.GetType();
    return Assembly.GetAssembly(type).GetName().Version!.ToString().Substring(0, 3);
}

void AddScoped(IServiceCollection services)
{
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
    services.AddScoped<IBusinessLogicService, BusinessLogicService>();
    services.AddScoped<IAuthRepository, AuthRepository>();
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<ICategoryRepository, CategoryRepository>();
    services.AddScoped<IProductRepository, ProductRepository>();
    services.AddScoped<ILogMarketRepository, LogMarketRepository>();
    services.AddScoped<IUnidadMedidaRepository, UnidadMedidaRepository>();
    services.AddScoped<IAuthService, AuthService>();
    services.AddScoped<IUserService, UserService>();
    services.AddScoped<ICategoryService, CategoryService>();
    services.AddScoped<IProductService, ProductService>();
    services.AddScoped<ILogMarketService, LogMarketService>();
    services.AddScoped<IUnidadMedidaService, UnidadMedidaService>();
}
