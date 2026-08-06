namespace Postcode.Importer.Abstractions
{
    public interface IPathResolver
    {
        string ResolveFilePath(string[] commandLineArguments);
        string? GetNamedArgument(
    string[] commandLineArguments,
    string argumentName);
    }
}
