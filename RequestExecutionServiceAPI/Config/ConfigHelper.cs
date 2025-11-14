using Microsoft.Extensions.Configuration;

namespace RequestExecutionService.Config
{
    public static class ConfigHelper
    {
        public static IConfigurationRoot LoadConfig()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(System.IO.Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile("Config/appsettings.example.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();
            return builder.Build();
        }
    }
}
