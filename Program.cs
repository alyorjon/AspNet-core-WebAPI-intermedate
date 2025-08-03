using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NoldanRestAPi.Data;
using NoldanRestAPi.Repositories.Users;
using NoldanRestAPi.Services.CounterService;
using NoldanRestAPi.Services.HelloWorld;
using NoldanRestAPi.Services.Users;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddDbContext<ApplicationDbContext>(options=>options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Device Management API",
        Version = "v1",
        Description = "API for managing devices"
    });

    // XML comments qo'shish (ixtiyoriy)
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

}
);
builder.Services.AddTransient<IServiceA, ServiceA>();
builder.Services.AddTransient<IServiceB, ServiceB>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddSingleton<SingletoneSerice>();
builder.Services.AddScoped<ScoppedService>();
builder.Services.AddTransient<ParentTransientService>();
builder.Services.AddTransient<TransientService>();
builder.Services.AddTransient<IServiceC,ServiceC>();
builder.Services.AddTransient<IUserService,UserService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
