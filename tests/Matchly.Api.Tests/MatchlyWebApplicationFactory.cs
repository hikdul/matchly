using Matchly.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Matchly.Api.Tests;

public sealed class MatchlyWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"matchly-api-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var toRemove = services
                .Where(descriptor =>
                    descriptor.ServiceType.Namespace?.StartsWith(
                        "Microsoft.EntityFrameworkCore") == true
                    || descriptor.ServiceType.Namespace?.StartsWith("Npgsql") == true)
                .ToList();

            foreach (var descriptor in toRemove)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<MatchlyDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
