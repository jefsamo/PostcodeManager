using Postcode.Importer.Abstractions;

namespace Postcode.Importer;

public sealed class ConsoleWriter : IConsoleWriter
{
    public void WriteInformation(string message)
    {
        Console.WriteLine(message);
    }

    public void WriteSuccess(string message)
    {
        WriteWithColor(
            message,
            ConsoleColor.Green);
    }

    public void WriteWarning(string message)
    {
        WriteWithColor(
            message,
            ConsoleColor.Yellow);
    }

    public void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine(message);
        Console.ResetColor();
    }

    private static void WriteWithColor(
        string message,
        ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}