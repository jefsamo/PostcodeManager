using Microsoft.AspNetCore.HttpLogging;
using Postcode.Api.Repositories;
using Postcode.Api.Services;
using System.Text.Json.Serialization;

namespace Postcode.Api;

public sealed class Startup
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public Startup(
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services
            .AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(
                        namingPolicy: null,
                        allowIntegerValues: false));
            });

        services.AddHttpLogging(options =>
        {
            options.LoggingFields =
                HttpLoggingFields.RequestMethod |
                HttpLoggingFields.RequestPath |
                HttpLoggingFields.ResponseStatusCode |
                HttpLoggingFields.Duration;
        });

        services.AddSingleton<
            IPostcodeRepository,
            InMemoryPostcodeRepository>();

        services.AddScoped<
            IPostcodeService,
            PostcodeService>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
    }

    public void Configure(WebApplication app)
    {
        if (_environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseHttpLogging();

        app.UseAuthorization();

        app.MapControllers();

        app.MapGet(
            "/health",
            () => Results.Ok(new
            {
                status = "Healthy",
                timestampUtc = DateTimeOffset.UtcNow
            }));
    }
}