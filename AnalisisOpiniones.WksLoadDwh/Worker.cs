using Microsoft.Extensions.Logging;
using AnalisiOpiniones.Application.Interfaces;
using AnalisiOpiniones.Domain.Entities.Csv;
using AnalisiOpiniones.Domain.Entities.Db;
using AnalisiOpiniones.Domain.Entities.Api;
using AnalisiOpiniones.Persistence.DataLoader;

namespace AnalisisInventario.WksLoadDwh
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IExtractor<OpinioneCsv> _csvExtractor;
        private readonly IExtractor<OpinionDb> _dbExtractor;
        private readonly IExtractor<OpinionApi> _apiExtractor;
        private readonly DwhLoader _dwhLoader; // ? AGREGAR ESTO

        public Worker(
            ILogger<Worker> logger,
            IExtractor<OpinioneCsv> csvExtractor,
            IExtractor<OpinionDb> dbExtractor,
            IExtractor<OpinionApi> apiExtractor,
            DwhLoader dwhLoader) // ? AGREGAR ESTO
        {
            _logger = logger;
            _csvExtractor = csvExtractor;
            _dbExtractor = dbExtractor;
            _apiExtractor = apiExtractor;
            _dwhLoader = dwhLoader; // ? AGREGAR ESTO
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("====== INICIANDO PROCESO ETL ======");
                    _logger.LogInformation("Fecha/Hora: {time}", DateTimeOffset.Now);

                    // === EXTRACT ===
                    _logger.LogInformation("FASE 1: EXTRACCIÓN");
                    var csvTask = _csvExtractor.ExtractAsync(stoppingToken);
                    var dbTask = _dbExtractor.ExtractAsync(stoppingToken);
                    var apiTask = _apiExtractor.ExtractAsync(stoppingToken);

                    await Task.WhenAll(csvTask, dbTask, apiTask);

                    var csvOpinions = csvTask.Result;
                    var dbOpinions = dbTask.Result;
                    var apiOpinions = apiTask.Result;

                    _logger.LogInformation(
                        "Extracción completada - CSV: {CsvCount}, DB: {DbCount}, API: {ApiCount}",
                        csvOpinions.Count, dbOpinions.Count, apiOpinions.Count);

                    // === TRANSFORM & LOAD ===
                    _logger.LogInformation("FASE 2 y 3: TRANSFORMACIÓN Y CARGA");
                    await _dwhLoader.LoadOpinionsAsync(csvOpinions, dbOpinions, apiOpinions, stoppingToken);

                    _logger.LogInformation("====== PROCESO ETL COMPLETADO EXITOSAMENTE ======");

                    // Ejecutar cada 1 hora
                    _logger.LogInformation("Próxima ejecución en 1 hora...");
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error en el proceso ETL");
                    _logger.LogInformation("Reintentando en 5 minutos...");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }
    }
}