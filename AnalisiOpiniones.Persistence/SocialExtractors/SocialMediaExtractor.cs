using AnalisiOpiniones.Application.Interfaces;
using AnalisiOpiniones.Domain.Entities.Api;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace AnalisiOpniones.Persistence.SocialExtractors
{
    public class SocialMediaExtractor : IExtractor<OpinionApi>
    {
        private readonly string _connectionString;
        private readonly ILogger<SocialMediaExtractor> _logger;

        public SocialMediaExtractor(string connectionString, ILogger<SocialMediaExtractor> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public async Task<List<OpinionApi>> ExtractAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.LogInformation("Iniciando extracción desde tabla Comentarios_Sociales");

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(stoppingToken);

                var query = @"
                    SELECT 
                        cs.IdComment AS Id,
                        c.Nombre AS UserName,
                        c.Email AS UserEmail,
                        cs.Comentario AS Comment,
                        CASE 
                            WHEN cs.Comentario LIKE '%perfecto%' OR cs.Comentario LIKE '%rápido%' OR cs.Comentario LIKE '%excelente%' THEN 5
                            WHEN cs.Comentario LIKE '%bien%' OR cs.Comentario LIKE '%suficiente%' OR cs.Comentario LIKE '%satisface%' THEN 4
                            WHEN cs.Comentario LIKE '%regular%' OR cs.Comentario LIKE '%básico%' OR cs.Comentario LIKE '%información%' THEN 3
                            WHEN cs.Comentario LIKE '%no cumple%' OR cs.Comentario LIKE '%tardío%' OR cs.Comentario LIKE '%dañado%' THEN 2
                            WHEN cs.Comentario LIKE '%no funciona%' OR cs.Comentario LIKE '%decepcion%' OR cs.Comentario LIKE '%insatisfecho%' THEN 1
                            ELSE 3
                        END AS Score,
                        CAST(cs.IdProducto AS NVARCHAR(50)) AS ProductCode,
                        cs.Fecha AS CreatedAt,
                        cs.Fuente AS Category
                    FROM Comentarios_Sociales cs
                    INNER JOIN Cliente c ON cs.IdCliente = c.IdCliente
                    WHERE cs.Fecha >= DATEADD(DAY, -365, GETDATE())
                    ORDER BY cs.Fecha DESC";

                var result = await connection.QueryAsync<OpinionApi>(query);
                var opinions = result?.ToList() ?? new List<OpinionApi>();

                _logger.LogInformation("Se extrajeron {Count} comentarios de redes sociales", opinions.Count);
                return opinions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer Comentarios Sociales");
                throw;
            }
        }
    }
}