using AnalisisInventario.WksLoadDwh;
using AnalisiOpiniones.Application.Interfaces;
using AnalisiOpiniones.Domain.Entities.Csv;
using AnalisiOpiniones.Domain.Entities.Db;
using AnalisiOpiniones.Domain.Entities.Api;
using AnalisiOpniones.Persistence.CvExtractors;
using AnalisiOpniones.Persistence.DbExtractors;
using AnalisiOpniones.Persistence.SocialExtractors;
using AnalisiOpiniones.Persistence.DataLoader;
using Serilog;

// ========================================
// CONFIGURAR SERILOG PARA LOGGING AVANZADO
// ========================================
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/etl-log-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("??????????????????????????????????????????????????????");
    Log.Information("?  SISTEMA ETL - ANÁLISIS DE OPINIONES              ?");
    Log.Information("??????????????????????????????????????????????????????");
    Log.Information("Usuario: eudyyuniorramires");
    Log.Information("Fecha: {Date}", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"));
    Log.Information("");

    var builder = Host.CreateApplicationBuilder(args);

    // ========================================
    // CONFIGURAR SERILOG EN EL HOST
    // ========================================
    builder.Services.AddSerilog();

    // ========================================
    // LEER CONFIGURACIONES DEL appsettings.json
    // ========================================
    var csvPath = builder.Configuration["DataSources:CsvPath"]
        ?? throw new InvalidOperationException("? CsvPath no está configurado en appsettings.json");

    var dbConnection = builder.Configuration["DataSources:DatabaseConnection"]
        ?? throw new InvalidOperationException("? DatabaseConnection no está configurado en appsettings.json");

    var dwhConnection = builder.Configuration["DataWarehouse:ConnectionString"]
        ?? throw new InvalidOperationException("? DataWarehouse ConnectionString no está configurado en appsettings.json");

    Log.Information("?? Configuraciones cargadas:");
    Log.Information("  ?? CSV Path: {CsvPath}", csvPath);
    Log.Information("  ?? BD Origen: Sistema_Analisis");
    Log.Information("  ?? DWH Destino: OpinionAnalyticsDWH");
    Log.Information("");

    // ========================================
    // REGISTRAR HttpClient (para futuros extractores de API externa)
    // ========================================
    builder.Services.AddHttpClient();

    // ========================================
    // REGISTRAR EXTRACTORES
    // ========================================
    Log.Information("?? Registrando servicios...");

    // Extractor CSV
    builder.Services.AddSingleton<IExtractor<OpinioneCsv>>(sp =>
    {
        var logger = sp.GetRequiredService<ILogger<CsvExtractor>>();
        Log.Information("  ?? CsvExtractor registrado");
        return new CsvExtractor(csvPath, logger);
    });

    // Extractor Database (Encuestas)
    builder.Services.AddSingleton<IExtractor<OpinionDb>>(sp =>
    {
        var logger = sp.GetRequiredService<ILogger<DatabaseExtractor>>();
        Log.Information("  ?? DatabaseExtractor registrado");
        return new DatabaseExtractor(dbConnection, logger);
    });

    // Extractor Social Media (Comentarios_Sociales)
    builder.Services.AddSingleton<IExtractor<OpinionApi>>(sp =>
    {
        var logger = sp.GetRequiredService<ILogger<SocialMediaExtractor>>();
        Log.Information("  ?? SocialMediaExtractor registrado");
        return new SocialMediaExtractor(dbConnection, logger);
    });

    // DataLoader (DwhLoader)
    builder.Services.AddSingleton(sp =>
    {
        var logger = sp.GetRequiredService<ILogger<DwhLoader>>();
        Log.Information("  ?? DwhLoader registrado");
        return new DwhLoader(dwhConnection, logger);
    });

    Log.Information("");
    Log.Information("? Todos los servicios registrados correctamente");
    Log.Information("");

    // ========================================
    // REGISTRAR EL WORKER SERVICE
    // ========================================
    builder.Services.AddHostedService<Worker>();

    var host = builder.Build();

    Log.Information("?? Aplicación iniciada correctamente");
    Log.Information("??  Presiona Ctrl+C para detener el servicio");
    Log.Information("");
    host.Run();
}
catch (Exception ex)
{
    Log.Fatal("");
    Log.Fatal("??????????????????????????????????????????????????????");
    Log.Fatal("?  ? ERROR FATAL - LA APLICACIÓN NO PUDO INICIAR    ?");
    Log.Fatal("??????????????????????????????????????????????????????");
    Log.Fatal(ex, "Detalles del error:");
    Log.Fatal("");
 
    return 1;
}
finally
{
    Log.Information("Cerrando aplicación...");
    Log.CloseAndFlush();
}

return 0;