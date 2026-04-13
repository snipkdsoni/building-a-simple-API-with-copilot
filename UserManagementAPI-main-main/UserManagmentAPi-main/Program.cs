using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Database Context
builder.Services.AddDbContext<UserContext>(opt =>
    opt.UseInMemoryDatabase("UserList"));

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Add custom middlewares in the required order
// 1. Error-handling middleware first
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication middleware next
app.UseMiddleware<AuthenticationMiddleware>();

// 3. Logging middleware last
app.UseMiddleware<LoggingMiddleware>();

app.MapControllers();

app.Run();
