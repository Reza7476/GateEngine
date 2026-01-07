namespace GateEngine.API.Configurations.ConnectionStrings;

public static class ConnectionStringConfiguration
{
    public static string GetProjectConnectionString(string environmentName, string contentRootPath)
    {

        var builder = new ConfigurationBuilder()
            .SetBasePath(contentRootPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
            .AddEnvironmentVariables();
        var config = builder.Build();

        var dbUserName = string.Empty;
        var dbPassword = string.Empty;
        var connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
        if (environmentName == Environments.Development)
        {
            dbUserName = Environment.GetEnvironmentVariable("DB_POSTGRSQL_USER");
            dbPassword = Environment.GetEnvironmentVariable("DB_PASS");
        }
        connectionString = connectionString
                .Replace("${DB_USER}", dbUserName ?? "")
                .Replace("${DB_PASS}", dbPassword ?? "");
        return connectionString;
    }
}
