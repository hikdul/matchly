using Matchly.Api.Filters;
using Matchly.Application.Users;
using Matchly.Infrastructure;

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

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program
{
}
