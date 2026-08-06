namespace Postcode.Importer.Abstractions;

public interface IConsoleWriter
{
    void WriteInformation(string message);

    void WriteSuccess(string message);

    void WriteWarning(string message);

    void WriteError(string message);
}