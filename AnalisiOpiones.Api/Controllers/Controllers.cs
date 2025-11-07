using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Dapper;

namespace AnalisiOpiniones.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class OpinionesController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly ILogger<OpinionesController> _logger;

        public OpinionesController(IConfiguration configuration, ILogger<OpinionesController> logger)
        {
            _connectionString = configuration.GetConnectionString("DataWarehouse")
                ?? throw new InvalidOperationException("DataWarehouse connection string not found");
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOpiniones()
        {
            try
            {
                _logger.LogInformation("Consultando todas las opiniones desde la API");

                using var connection = new SqlConnection(_connectionString);

                var query = @"
                    SELECT 
                        f.OpinionID,
                        t.Fecha,
                        t.Año,
                        t.Mes,
                        t.NombreMes,
                        t.Trimestre,
                        p.NombreProducto,
                        p.Categoria AS ProductoCategoria,
                        c.NombreCompleto AS ClienteNombre,
                        c.Email AS ClienteEmail,
                        fu.NombreFuente,
                        fu.TipoFuente,
                        cl.TipoClasificacion,
                        cl.Sentimiento,
                        f.PuntajeSatisfaccion,
                        f.FechaCarga
                    FROM Fact_Opiniones f
                    INNER JOIN Dim_Tiempo t ON f.TiempoID = t.TiempoID
                    INNER JOIN Dim_Producto p ON f.ProductoID = p.ProductoID
                    INNER JOIN Dim_Cliente c ON f.ClienteID = c.ClienteID
                    INNER JOIN Dim_Fuente fu ON f.FuenteID = fu.FuenteID
                    INNER JOIN Dim_Clasificacion cl ON f.ClasificacionID = cl.ClasificacionID
                    ORDER BY f.FechaCarga DESC";

                var opiniones = await connection.QueryAsync(query);

                _logger.LogInformation("Se consultaron {Count} opiniones desde la API", opiniones.Count());

                return Ok(new
                {
                    success = true,
                    total = opiniones.Count(),
                    data = opiniones,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar opiniones desde la API");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al obtener las opiniones",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Obtiene una opinión específica por ID
        /// </summary>
        /// <param name="id">ID de la opinión</param>
        /// <returns>Opinión encontrada</returns>
        /// <response code="200">Retorna la opinión encontrada</response>
        /// <response code="404">Opinión no encontrada</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOpinionById(int id)
        {
            try
            {
                _logger.LogInformation("Consultando opinión {Id} desde la API", id);

                using var connection = new SqlConnection(_connectionString);

                var query = @"
                    SELECT 
                        f.OpinionID,
                        t.Fecha,
                        t.Año,
                        t.NombreMes,
                        p.NombreProducto,
                        p.Categoria AS ProductoCategoria,
                        c.NombreCompleto AS ClienteNombre,
                        c.Email AS ClienteEmail,
                        fu.NombreFuente,
                        cl.TipoClasificacion,
                        cl.Sentimiento,
                        f.PuntajeSatisfaccion,
                        f.FechaCarga
                    FROM Fact_Opiniones f
                    INNER JOIN Dim_Tiempo t ON f.TiempoID = t.TiempoID
                    INNER JOIN Dim_Producto p ON f.ProductoID = p.ProductoID
                    INNER JOIN Dim_Cliente c ON f.ClienteID = c.ClienteID
                    INNER JOIN Dim_Fuente fu ON f.FuenteID = fu.FuenteID
                    INNER JOIN Dim_Clasificacion cl ON f.ClasificacionID = cl.ClasificacionID
                    WHERE f.OpinionID = @Id";

                var opinion = await connection.QueryFirstOrDefaultAsync(query, new { Id = id });

                if (opinion == null)
                {
                    _logger.LogWarning("Opinión {Id} no encontrada", id);
                    return NotFound(new { success = false, message = $"Opinión con ID {id} no encontrada" });
                }

                return Ok(new { success = true, data = opinion });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar opinión {Id}", id);
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene estadísticas generales de opiniones
        /// </summary>
        /// <returns>Estadísticas calculadas</returns>
        [HttpGet("estadisticas")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEstadisticas()
        {
            try
            {
                _logger.LogInformation("Consultando estadísticas generales");

                using var connection = new SqlConnection(_connectionString);

                var query = @"
                    SELECT 
                        COUNT(*) AS TotalOpiniones,
                        CAST(AVG(CAST(f.PuntajeSatisfaccion AS FLOAT)) AS DECIMAL(4,2)) AS PromedioSatisfaccion,
                        SUM(CASE WHEN f.PuntajeSatisfaccion >= 4 THEN 1 ELSE 0 END) AS Positivas,
                        SUM(CASE WHEN f.PuntajeSatisfaccion = 3 THEN 1 ELSE 0 END) AS Neutras,
                        SUM(CASE WHEN f.PuntajeSatisfaccion <= 2 THEN 1 ELSE 0 END) AS Negativas,
                        MIN(t.Fecha) AS FechaInicio,
                        MAX(t.Fecha) AS FechaFin,
                        COUNT(DISTINCT p.ProductoID) AS TotalProductos,
                        COUNT(DISTINCT c.ClienteID) AS TotalClientes
                    FROM Fact_Opiniones f
                    INNER JOIN Dim_Tiempo t ON f.TiempoID = t.TiempoID
                    INNER JOIN Dim_Producto p ON f.ProductoID = p.ProductoID
                    INNER JOIN Dim_Cliente c ON f.ClienteID = c.ClienteID";

                var estadisticas = await connection.QueryFirstAsync(query);

                return Ok(new
                {
                    success = true,
                    data = estadisticas,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular estadísticas");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene opiniones filtradas por fuente de datos
        /// </summary>
        /// <param name="fuente">Nombre de la fuente (Encuestas_Internas, API_Comentarios, etc.)</param>
        /// <returns>Lista de opiniones de la fuente especificada</returns>
        [HttpGet("por-fuente/{fuente}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOpinionesPorFuente(string fuente)
        {
            try
            {
                _logger.LogInformation("Consultando opiniones por fuente: {Fuente}", fuente);

                using var connection = new SqlConnection(_connectionString);

                var query = @"
                    SELECT 
                        f.OpinionID,
                        t.Fecha,
                        p.NombreProducto,
                        c.NombreCompleto AS ClienteNombre,
                        cl.Sentimiento,
                        f.PuntajeSatisfaccion,
                        f.FechaCarga
                    FROM Fact_Opiniones f
                    INNER JOIN Dim_Tiempo t ON f.TiempoID = t.TiempoID
                    INNER JOIN Dim_Producto p ON f.ProductoID = p.ProductoID
                    INNER JOIN Dim_Cliente c ON f.ClienteID = c.ClienteID
                    INNER JOIN Dim_Fuente fu ON f.FuenteID = fu.FuenteID
                    INNER JOIN Dim_Clasificacion cl ON f.ClasificacionID = cl.ClasificacionID
                    WHERE fu.NombreFuente LIKE @Fuente
                    ORDER BY f.FechaCarga DESC";

                var opiniones = await connection.QueryAsync(query, new { Fuente = $"%{fuente}%" });

                return Ok(new
                {
                    success = true,
                    fuente = fuente,
                    total = opiniones.Count(),
                    data = opiniones
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar opiniones por fuente");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene opiniones filtradas por sentimiento
        /// </summary>
        /// <param name="sentimiento">Tipo de sentimiento (Positivo, Neutral, Negativo)</param>
        /// <returns>Lista de opiniones con el sentimiento especificado</returns>
        [HttpGet("por-sentimiento/{sentimiento}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOpinionesPorSentimiento(string sentimiento)
        {
            try
            {
                _logger.LogInformation("Consultando opiniones por sentimiento: {Sentimiento}", sentimiento);

                using var connection = new SqlConnection(_connectionString);

                var query = @"
                    SELECT 
                        f.OpinionID,
                        t.Fecha,
                        p.NombreProducto,
                        c.NombreCompleto AS ClienteNombre,
                        fu.NombreFuente,
                        cl.TipoClasificacion,
                        f.PuntajeSatisfaccion,
                        f.FechaCarga
                    FROM Fact_Opiniones f
                    INNER JOIN Dim_Tiempo t ON f.TiempoID = t.TiempoID
                    INNER JOIN Dim_Producto p ON f.ProductoID = p.ProductoID
                    INNER JOIN Dim_Cliente c ON f.ClienteID = c.ClienteID
                    INNER JOIN Dim_Fuente fu ON f.FuenteID = fu.FuenteID
                    INNER JOIN Dim_Clasificacion cl ON f.ClasificacionID = cl.ClasificacionID
                    WHERE cl.Sentimiento LIKE @Sentimiento
                    ORDER BY f.FechaCarga DESC";

                var opiniones = await connection.QueryAsync(query, new { Sentimiento = $"%{sentimiento}%" });

                return Ok(new
                {
                    success = true,
                    sentimiento = sentimiento,
                    total = opiniones.Count(),
                    data = opiniones
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar opiniones por sentimiento");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene los productos con más opiniones
        /// </summary>
        /// <param name="top">Cantidad de productos a retornar (por defecto 10)</param>
        /// <returns>Lista de productos ordenados por cantidad de opiniones</returns>
        [HttpGet("top-productos")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopProductos([FromQuery] int top = 10)
        {
            try
            {
                _logger.LogInformation("Consultando top {Top} productos", top);

                using var connection = new SqlConnection(_connectionString);

                var query = $@"
                    SELECT TOP ({top})
                        p.NombreProducto,
                        p.Categoria,
                        COUNT(*) AS TotalOpiniones,
                        CAST(AVG(CAST(f.PuntajeSatisfaccion AS FLOAT)) AS DECIMAL(4,2)) AS PromedioSatisfaccion,
                        SUM(CASE WHEN f.PuntajeSatisfaccion >= 4 THEN 1 ELSE 0 END) AS Positivas,
                        SUM(CASE WHEN f.PuntajeSatisfaccion = 3 THEN 1 ELSE 0 END) AS Neutras,
                        SUM(CASE WHEN f.PuntajeSatisfaccion <= 2 THEN 1 ELSE 0 END) AS Negativas
                    FROM Fact_Opiniones f
                    INNER JOIN Dim_Producto p ON f.ProductoID = p.ProductoID
                    GROUP BY p.NombreProducto, p.Categoria
                    ORDER BY TotalOpiniones DESC";

                var productos = await connection.QueryAsync(query);

                return Ok(new
                {
                    success = true,
                    total = productos.Count(),
                    data = productos
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar top productos");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene la distribución de opiniones por mes
        /// </summary>
        /// <returns>Lista de opiniones agrupadas por año y mes</returns>
        [HttpGet("por-mes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOpinionesPorMes()
        {
            try
            {
                _logger.LogInformation("Consultando distribución por mes");

                using var connection = new SqlConnection(_connectionString);

                var query = @"
                    SELECT 
                        t.Año,
                        t.Mes,
                        t.NombreMes,
                        COUNT(*) AS TotalOpiniones,
                        CAST(AVG(CAST(f.PuntajeSatisfaccion AS FLOAT)) AS DECIMAL(4,2)) AS PromedioSatisfaccion,
                        SUM(CASE WHEN f.PuntajeSatisfaccion >= 4 THEN 1 ELSE 0 END) AS Positivas,
                        SUM(CASE WHEN f.PuntajeSatisfaccion = 3 THEN 1 ELSE 0 END) AS Neutras,
                        SUM(CASE WHEN f.PuntajeSatisfaccion <= 2 THEN 1 ELSE 0 END) AS Negativas
                    FROM Fact_Opiniones f
                    INNER JOIN Dim_Tiempo t ON f.TiempoID = t.TiempoID
                    GROUP BY t.Año, t.Mes, t.NombreMes
                    ORDER BY t.Año, t.Mes";

                var distribucion = await connection.QueryAsync(query);

                return Ok(new
                {
                    success = true,
                    total = distribucion.Count(),
                    data = distribucion
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar distribución por mes");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}