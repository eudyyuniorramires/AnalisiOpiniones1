using AnalisisInventario.WksLoadDwh;
using AnalisiOpiniones.Application.Interfaces;
using AnalisiOpiniones.Domain.Entities.Csv;
using AnalisiOpiniones.Domain.Entities.Db;
using AnalisiOpiniones.Domain.Entities.Api;
using AnalisiOpniones.Persistence.CvExtractors;
using AnalisiOpniones.Persistence.DbExtractors;
using AnalisiOpniones.Persistence.ApiExtractors;
using AnalisiOpiniones.Persistence.DataLoader;
using Serilog;

namespace AnalisisOpiniones.WksLoadDwh
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Configurar Serilog para logging avanzado
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("logs/etl-log-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                Log.Information("========================================");
                Log.Information("Iniciando Worker Service - Análisis de Opiniones ETL");
                Log.Information("Fecha: {Date}", DateTime.Now);
                Log.Information("========================================");

                var builder = Host.CreateApplicationBuilder(args);

                // Configurar Serilog
                builder.Services.AddSerilog();

                // Leer configuraciones del appsettings.json
                var csvPath = builder.Configuration["DataSources:CsvPath"]
                    ?? throw new InvalidOperationException("CsvPath no configurado");
                var dbConnection = builder.Configuration["DataSources:DatabaseConnection"]
                    ?? throw new InvalidOperationException("DatabaseConnection no configurado");
                var apiUrl = builder.Configuration["DataSources:ApiUrl"]
                    ?? throw new InvalidOperationException("ApiUrl no configurado");
                var dwhConnection = builder.Configuration["DataWarehouse:ConnectionString"]
                    ?? throw new InvalidOperationException("DataWarehouse ConnectionString no configurado");

                Log.Information("Configuraciones cargadas:");
                Log.Information("  - CSV Path: {CsvPath}", csvPath);
                Log.Information("  - DB Connection: {DbConnection}", MaskConnectionString(dbConnection));
                Log.Information("  - API URL: {ApiUrl}", apiUrl);
                Log.Information("  - DWH Connection: {DwhConnection}", MaskConnectionString(dwhConnection));

                // Registrar HttpClient para ApiExtractor
                builder.Services.AddHttpClient();

                // Registrar Extractores como servicios Singleton
                builder.Services.AddSingleton<IExtractor<OpinioneCsv>>(sp =>
                {
                    var logger = sp.GetRequiredService<ILogger<CsvExtractor>>();
                    Log.Information("Registrando CsvExtractor con ruta: {Path}", csvPath);
                    return new CsvExtractor(csvPath, logger);
                });

                builder.Services.AddSingleton<IExtractor<OpinionDb>>(sp =>
                {
                    var logger = sp.GetRequiredService<ILogger<DatabaseExtractor>>();
                    Log.Information("Registrando DatabaseExtractor");
                    return new DatabaseExtractor(dbConnection, logger);
                });

                builder.Services.AddSingleton<IExtractor<OpinionApi>>(sp =>
                {
                    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
                    var logger = sp.GetRequiredService<ILogger<ApiExtractor>>();
                    Log.Information("Registrando ApiExtractor con URL: {Url}", apiUrl);
                    return new ApiExtractor(httpClientFactory, apiUrl, logger);
                });

                // Registrar DataLoader (DwhLoader)
                builder.Services.AddSingleton(sp =>
                {
                    var logger = sp.GetRequiredService<ILogger<DwhLoader>>();
                    Log.Information("Registrando DwhLoader");
                    return new DwhLoader(dwhConnection, logger);
                });

                // Registrar el Worker Service
                builder.Services.AddHostedService<Worker>();

                Log.Information("Todos los servicios registrados correctamente");

                var host = builder.Build();

                Log.Information("Aplicación iniciada. Presiona Ctrl+C para detener.");
                host.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "La aplicación falló al iniciar");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        // Método helper para ocultar contraseñas en los logs
        private static string MaskConnectionString(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
                return "[VACÍO]";

            // Ocultar password si existe
            var parts = connectionString.Split(';');
            var masked = parts.Select(part =>
            {
                if (part.Trim().StartsWith("Password=", StringComparison.OrdinalIgnoreCase) ||
                    part.Trim().StartsWith("Pwd=", StringComparison.OrdinalIgnoreCase))
                {
                    return "Password=****";
                }
                return part;
            });

            return string.Join(";", masked);
        }
    }
}