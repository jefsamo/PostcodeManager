using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Postcode.Api.Repositories;

namespace Postcode.Api.Tests.Integration;

public sealed class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            ServiceDescriptor? existingRegistration =
                services.SingleOrDefault(
                    descriptor =>
                        descriptor.ServiceType ==
                        typeof(IPostcodeRepository));

            if (existingRegistration is not null)
            {
                services.Remove(existingRegistration);
            }

            services.AddSingleton<
                IPostcodeRepository,
                InMemoryPostcodeRepository>();
        });
    }
}