using Postcode.Importer.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postcode.Importer.Services
{
    class PathResolver : IPathResolver
    {
        public string ResolveFilePath(string[] commandLineArguments)
        {
            string? configuredFilePath =
                GetNamedArgument(commandLineArguments, "--file");

            if (!string.IsNullOrWhiteSpace(configuredFilePath))
            {
                return Path.GetFullPath(
                    configuredFilePath.Trim('"'));
            }

            return Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "Postcodes.txt");
        }

        public string? GetNamedArgument(
    string[] commandLineArguments,
    string argumentName)
        {
            for (int index = 0;
                 index < commandLineArguments.Length;
                 index++)
            {
                if (!string.Equals(
                        commandLineArguments[index],
                        argumentName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int valueIndex = index + 1;

                return valueIndex < commandLineArguments.Length
                    ? commandLineArguments[valueIndex]
                    : null;
            }

            return null;
        }
    }
}
