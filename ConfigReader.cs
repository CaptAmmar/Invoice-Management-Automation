using Microsoft.Extensions.Configuration;
using System.IO;

public static class ConfigReader
{
    private static IConfigurationRoot config;

    static ConfigReader()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        config = builder.Build();
    }

    public static string Get(string key)
    {
        return config[key];
    }
}
