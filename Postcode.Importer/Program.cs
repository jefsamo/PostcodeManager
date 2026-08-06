using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Postcode.Importer;
using Postcode.Importer.Abstractions;
using Postcode.Importer.Api;
using Postcode.Importer.Configuration;
using Postcode.Importer.Models;
using Postcode.Importer.Parsing;
using Postcode.Importer.Services;

HostApplicationBuilder builder =
    Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();

builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
});

builder.Services.AddSingleton<
    IPathResolver,
    PathResolver>();

builder.Services.AddSingleton<
    IConsoleWriter,
    ConsoleWriter>();

builder.Services.AddSingleton<
    IPostcodeLineParser,
    SqlPostcodeLineParser>();

builder.Services.AddSingleton<
    ImporterOptionsResolver>();

ImporterOptionsResolver temporaryResolver =
    new(new PathResolver());

if (!temporaryResolver.TryResolve(
        args,
        out ImporterOptions? importerOptions,
        out string? configurationError))
{
    var consoleWriter = new ConsoleWriter();

    consoleWriter.WriteError(
        configurationError ??
        "The importer configuration is invalid.");

    return 1;
}

builder.Services.AddSingleton(importerOptions!);

builder.Services.AddHttpClient<
    IPostcodeApiClient,
    PostcodeApiClient>(
    client =>
    {
        client.BaseAddress =
            importerOptions!.ApiBaseUri;

        client.Timeout =
            TimeSpan.FromMinutes(2);
    });

builder.Services.AddTransient<
    IPostcodeImportService,
    PostcodeImportService>();

using IHost host = builder.Build();

using var cancellationTokenSource =
    new CancellationTokenSource();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellationTokenSource.Cancel();

    Console.WriteLine();
    Console.WriteLine("Cancellation requested...");
};

IPostcodeImportService importService =
    host.Services.GetRequiredService<
        IPostcodeImportService>();

ImportSummary summary =
    await importService.ImportAsync(
        importerOptions!,
        cancellationTokenSource.Token);

return summary.WasSuccessful
    ? 0
    : 2;