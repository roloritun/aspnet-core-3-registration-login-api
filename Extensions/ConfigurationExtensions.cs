using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace Microsoft.Extensions.Configuration
{
    public static class ConfigurationExtensions
    {
        /// <summary>
        /// Automatically loads .env file if it exists (like Node.js, Django, etc.)
        /// </summary>
        public static IConfigurationBuilder AddDotEnvFile(this IConfigurationBuilder builder, string path = ".env")
        {
            if (!File.Exists(path))
                return builder;

            try
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    var parts = line.Split('=', 2);
                    if (parts.Length == 2)
                    {
                        var key = parts[0].Trim();
                        var value = parts[1].Trim().Trim('"');
                        Environment.SetEnvironmentVariable(key, value);
                    }
                }
            }
            catch (Exception ex)
            {
                // Silently fail - just like other frameworks
                Console.WriteLine($"Warning: Could not load .env file: {ex.Message}");
            }

            return builder;
        }
    }
}