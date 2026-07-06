using Microsoft.Extensions.Configuration;

namespace Test.Core.Utilities;

public static class ConfigReader
{
    private static readonly IConfigurationRoot Configuration;

    static ConfigReader()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
    }

    public static string BaseUrl =>
        Configuration["AppSettings:BaseUrl"]!;
}