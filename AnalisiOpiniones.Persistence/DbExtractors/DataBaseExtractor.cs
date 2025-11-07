using AnalisiOpiniones.Application.Interfaces;
using AnalisiOpiniones.Domain.Entities.Db;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace AnalisiOpniones.Persistence.DbExtractors
{
    public class DatabaseExtractor : IExtractor<OpinionDb>
    {
        private readonly string _connectionString;
        private readonly ILogger<DatabaseExtractor> _logger;

        public DatabaseExtractor(string connectionString, ILogger<DatabaseExtractor> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public async Task<List<OpinionDb>> ExtractAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.LogInformation("Iniciando extracción desde tabla Encuestas");

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(stoppingToken);

                var query = @"
                    SELECT 
                        e.IdOpinion AS Id,
                        'Cliente_' + CAST(e.IdCliente AS NVARCHAR(50)) AS ClienteNombre,
                        'cliente' + CAST(e.IdCliente AS NVARCHAR(50)) + '@encuesta.com' AS ClienteEmail,
                        e.Comentario AS Reseña,
                        e.PuntajeSatisfaccion AS Rating,
                        CAST(e.IdProducto AS NVARCHAR(50)) AS ProductoId,
                        e.Fecha AS FechaReseña,
                        e.Clasificacion AS Tipo
                    FROM Encuestas e
                    ORDER BY e.Fecha DESC";

                var result = await connection.QueryAsync<OpinionDb>(query);
                var opinions = result?.ToList() ?? new List<OpinionDb>();

                _logger.LogInformation("Se extrajeron {Count} opiniones de la tabla Encuestas", opinions.Count);
                return opinions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer datos de la tabla Encuestas");
                return new List<OpinionDb>();
            }
        }
    }
}