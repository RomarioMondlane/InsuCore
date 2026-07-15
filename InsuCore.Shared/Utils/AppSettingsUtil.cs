using Microsoft.Extensions.Configuration;

namespace InsuCore.Shared.Utils
{
    public static class AppSettingsUtil
    {
        private static readonly IConfigurationRoot Configuration;

        static AppSettingsUtil()
        {
            var environment =
                Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile(
                    $"appsettings.{environment}.json",
                    optional: true,
                    reloadOnChange: true)
                .Build();
        }

        public static string? GetAppSetting(string key)
        {
            return Configuration[key];
        }

         
    }
}
