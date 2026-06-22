using FluentMigrator.Runner;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Template.Migrations;

public static class Program
{
    private const string AppSettingPath = "appsettings.json";
    private const string PersistenceConfigKey = "PersistenceConfig";

    public static void Main(string[] args)
    {
        try
        {
            var baseDir = Directory.GetCurrentDirectory();
            var settings = LoadSettings(args, baseDir);

            using var serviceProvider = CreateServices(settings, out var logger);

            logger.LogInformation("Starting migration process...");

            EnsureDatabaseExists(settings.ConnectionString, logger);

            var runner = serviceProvider.GetRequiredService<IMigrationRunner>();
            logger.LogInformation("Applying migrations...");

            runner.MigrateUp();

            logger.LogInformation("Migration completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Running Migration failed: {ex}");
        }
    }

    private static void EnsureDatabaseExists(string connectionString, ILogger logger)
    {
        var dbName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
        var masterConnection = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master"
        }.ConnectionString;

        var sql = $@"
            IF DB_ID(N'{dbName}') IS NULL 
                CREATE DATABASE [{dbName}]
        ";

        using var connection = new SqlConnection(masterConnection);
        using var command = new SqlCommand(sql, connection);

        try
        {
            logger.LogInformation("Checking if database '{DbName}' exists...", dbName);
            connection.Open();
            command.ExecuteNonQuery();
            logger.LogInformation("Database '{DbName}' checked/created.", dbName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to check/create database '{DbName}'", dbName);
            throw;
        }
    }

    private static ServiceProvider CreateServices(MigrationSettings settings, out ILogger logger)
    {
        var services = new ServiceCollection();

        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddConsole();
            loggingBuilder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddSqlServer()
                .WithGlobalConnectionString(settings.ConnectionString)
                .ScanIn(typeof(Program).Assembly).For.All());

        services.AddSingleton(settings);

        var provider = services.BuildServiceProvider();
        logger = provider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("MigrationRunner");

        return provider;
    }

    private static MigrationSettings LoadSettings(string[] args, string basePath)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile(AppSettingPath, optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        var settings = new MigrationSettings();
        config.Bind(PersistenceConfigKey, settings);

        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
            throw new InvalidOperationException("ConnectionString cannot be null or empty.");

        return settings;
    }
}

public class MigrationSettings
{
    public string ConnectionString { get; set; }
}