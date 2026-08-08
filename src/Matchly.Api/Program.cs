using Matchly.Api.Filters;
using Matchly.Application.Users;
using Matchly.Infrastructure;
using Matchly.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Matchly")
    ?? throw new InvalidOperationException(
        "Connection string 'Matchly' is not configured.");

builder.Services.AddControllers(options =>
    options.Filters.Add<DomainExceptionFilter>());

builder.Services.AddInfrastructure(connectionString);

builder.Services.AddScoped<CreateUserCommandHandler>();
builder.Services.AddScoped<GetUserQueryHandler>();
builder.Services.AddScoped<UpdateUserCommandHandler>();
builder.Services.AddScoped<DeleteUserCommandHandler>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<MatchlyDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program
{
}
