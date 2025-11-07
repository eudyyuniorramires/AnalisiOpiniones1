using AnalisiOpiniones.Domain.Entities.Csv;
using AnalisiOpiniones.Domain.Entities.Db;
using AnalisiOpiniones.Domain.Entities.Api;
using AnalisiOpiniones.Domain.Entities.Fact;
using AnalisiOpiniones.Domain.Entities.DataWareHouse;
using Microsoft.Extensions.Logging;
using Microsoft.Data.SqlClient;
using Dapper;

namespace AnalisiOpiniones.Persistence.DataLoader
{
    public class DwhLoader
    {
        private readonly string _connectionString;
        private readonly ILogger<DwhLoader> _logger;

        public DwhLoader(string connectionString, ILogger<DwhLoader> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public async Task LoadOpinionsAsync(
            List<OpinioneCsv> csvOpinions,
            List<OpinionDb> dbOpinions,
            List<OpinionApi> apiOpinions,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando carga al Data Warehouse");

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(cancellationToken);

                var totalLoaded = 0;

                // 1. TRANSFORMAR Y CARGAR desde CSV
                foreach (var csv in csvOpinions)
                {
                    await InsertFactOpinionAsync(connection, csv, cancellationToken);
                    totalLoaded++;
                }
                _logger.LogInformation("Cargadas {Count} opiniones desde CSV", csvOpinions.Count);

                // 2. TRANSFORMAR Y CARGAR desde DB
                foreach (var db in dbOpinions)
                {
                    await InsertFactOpinionAsync(connection, db, cancellationToken);
                    totalLoaded++;
                }
                _logger.LogInformation("Cargadas {Count} opiniones desde DB", dbOpinions.Count);

                // 3. TRANSFORMAR Y CARGAR desde API
                foreach (var api in apiOpinions)
                {
                    await InsertFactOpinionAsync(connection, api, cancellationToken);
                    totalLoaded++;
                }
                _logger.LogInformation("Cargadas {Count} opiniones desde API", apiOpinions.Count);

                _logger.LogInformation("Carga al Data Warehouse completada. Total: {Total} opiniones", totalLoaded);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar datos al Data Warehouse");
                throw;
            }
        }

        // TRANSFORMACIÓN Y CARGA para CSV
        private async Task InsertFactOpinionAsync(SqlConnection connection, OpinioneCsv csv, CancellationToken cancellationToken)
        {
            // Obtener o crear dimensiones
            var tiempoId = await GetOrCreateTiempoAsync(connection, csv.Fecha);
            var productoId = await GetOrCreateProductoAsync(connection, csv.ProductoNombre, "");
            var clienteId = await GetOrCreateClienteAsync(connection, csv.ClienteNombre, csv.ClienteEmail);
            var fuenteId = await GetOrCreateFuenteAsync(connection, "CSV_Encuestas", "CSV");
            var clasificacionId = await GetOrCreateClasificacionAsync(connection, csv.Clasificacion);

            // Insertar en Fact_Opiniones
            var query = @"
                INSERT INTO Fact_Opiniones 
                (TiempoID, ProductoID, ClienteID, FuenteID, ClasificacionID, PuntajeSatisfaccion, ConteoComentario)
                VALUES (@TiempoID, @ProductoID, @ClienteID, @FuenteID, @ClasificacionID, @Puntuacion, 1)";

            await connection.ExecuteAsync(query, new
            {
                TiempoID = tiempoId,
                ProductoID = productoId,
                ClienteID = clienteId,
                FuenteID = fuenteId,
                ClasificacionID = clasificacionId,
                Puntuacion = csv.Calificacion
            });
        }

        // TRANSFORMACIÓN Y CARGA para DB
        private async Task InsertFactOpinionAsync(SqlConnection connection, OpinionDb db, CancellationToken cancellationToken)
        {
            var tiempoId = await GetOrCreateTiempoAsync(connection, db.FechaReseña);
            var productoId = await GetOrCreateProductoAsync(connection, db.ProductoId, "");
            var clienteId = await GetOrCreateClienteAsync(connection, db.ClienteNombre, db.ClienteEmail);
            var fuenteId = await GetOrCreateFuenteAsync(connection, "BD_Reseñas", "Database");
            var clasificacionId = await GetOrCreateClasificacionAsync(connection, db.Tipo);

            var query = @"
                INSERT INTO Fact_Opiniones 
                (TiempoID, ProductoID, ClienteID, FuenteID, ClasificacionID, PuntajeSatisfaccion, ConteoComentario)
                VALUES (@TiempoID, @ProductoID, @ClienteID, @FuenteID, @ClasificacionID, @Puntuacion, 1)";

            await connection.ExecuteAsync(query, new
            {
                TiempoID = tiempoId,
                ProductoID = productoId,
                ClienteID = clienteId,
                FuenteID = fuenteId,
                ClasificacionID = clasificacionId,
                Puntuacion = db.Rating
            });
        }

        // TRANSFORMACIÓN Y CARGA para API
        private async Task InsertFactOpinionAsync(SqlConnection connection, OpinionApi api, CancellationToken cancellationToken)
        {
            var tiempoId = await GetOrCreateTiempoAsync(connection, api.CreatedAt);
            var productoId = await GetOrCreateProductoAsync(connection, api.ProductCode, "");
            var clienteId = await GetOrCreateClienteAsync(connection, api.UserName, api.UserEmail);
            var fuenteId = await GetOrCreateFuenteAsync(connection, "API_Comentarios", "API");
            var clasificacionId = await GetOrCreateClasificacionAsync(connection, api.Category);

            var query = @"
                INSERT INTO Fact_Opiniones 
                (TiempoID, ProductoID, ClienteID, FuenteID, ClasificacionID, PuntajeSatisfaccion, ConteoComentario)
                VALUES (@TiempoID, @ProductoID, @ClienteID, @FuenteID, @ClasificacionID, @Puntuacion, 1)";

            await connection.ExecuteAsync(query, new
            {
                TiempoID = tiempoId,
                ProductoID = productoId,
                ClienteID = clienteId,
                FuenteID = fuenteId,
                ClasificacionID = clasificacionId,
                Puntuacion = api.Score
            });
        }

        // === MÉTODOS HELPER PARA DIMENSIONES ===

        private async Task<int> GetOrCreateTiempoAsync(SqlConnection connection, DateTime fecha)
        {
            // Verificar si ya existe
            var query = "SELECT TiempoID FROM Dim_Tiempo WHERE Fecha = @Fecha";
            var result = await connection.QueryFirstOrDefaultAsync<int?>(query, new { Fecha = fecha.Date });

            if (result.HasValue) return result.Value;

            // Crear nuevo
            var insertQuery = @"
                INSERT INTO Dim_Tiempo (Fecha, Año, Mes, Dia, NombreMes, Trimestre, DiaSemana)
                VALUES (@Fecha, @Año, @Mes, @Dia, @NombreMes, @Trimestre, @DiaSemana);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.QuerySingleAsync<int>(insertQuery, new
            {
                Fecha = fecha.Date,
                Año = fecha.Year,
                Mes = fecha.Month,
                Dia = fecha.Day,
                NombreMes = fecha.ToString("MMMM", new System.Globalization.CultureInfo("es-ES")),
                Trimestre = (fecha.Month - 1) / 3 + 1,
                DiaSemana = fecha.ToString("dddd", new System.Globalization.CultureInfo("es-ES"))
            });
        }

        private async Task<int> GetOrCreateProductoAsync(SqlConnection connection, string nombreProducto, string codigo)
        {
            var query = "SELECT ProductoID FROM Dim_Producto WHERE NombreProducto = @Nombre";
            var result = await connection.QueryFirstOrDefaultAsync<int?>(query, new { Nombre = nombreProducto });

            if (result.HasValue) return result.Value;

            var insertQuery = @"
                INSERT INTO Dim_Producto (CodigoProducto, NombreProducto, Categoria, Marca)
                VALUES (@Codigo, @Nombre, @Categoria, @Marca);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.QuerySingleAsync<int>(insertQuery, new
            {
                Codigo = string.IsNullOrEmpty(codigo) ? nombreProducto : codigo,
                Nombre = nombreProducto,
                Categoria = "Sin categoría",
                Marca = "Sin marca"
            });
        }

        private async Task<int> GetOrCreateClienteAsync(SqlConnection connection, string nombre, string email)
        {
            var query = "SELECT ClienteID FROM Dim_Cliente WHERE Email = @Email";
            var result = await connection.QueryFirstOrDefaultAsync<int?>(query, new { Email = email });

            if (result.HasValue) return result.Value;

            var insertQuery = @"
                INSERT INTO Dim_Cliente (NombreCompleto, Email, Telefono, Ubicacion)
                VALUES (@Nombre, @Email, @Telefono, @Ubicacion);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.QuerySingleAsync<int>(insertQuery, new
            {
                Nombre = nombre,
                Email = email,
                Telefono = "",
                Ubicacion = ""
            });
        }

        private async Task<int> GetOrCreateFuenteAsync(SqlConnection connection, string nombre, string tipo)
        {
            var query = "SELECT FuenteID FROM Dim_Fuente WHERE NombreFuente = @Nombre";
            var result = await connection.QueryFirstOrDefaultAsync<int?>(query, new { Nombre = nombre });

            if (result.HasValue) return result.Value;

            var insertQuery = @"
                INSERT INTO Dim_Fuente (NombreFuente, TipoFuente, Descripcion)
                VALUES (@Nombre, @Tipo, @Descripcion);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.QuerySingleAsync<int>(insertQuery, new
            {
                Nombre = nombre,
                Tipo = tipo,
                Descripcion = $"Fuente de datos: {nombre}"
            });
        }

        private async Task<int> GetOrCreateClasificacionAsync(SqlConnection connection, string tipo)
        {
            var query = "SELECT ClasificacionID FROM Dim_Clasificacion WHERE TipoClasificacion = @Tipo";
            var result = await connection.QueryFirstOrDefaultAsync<int?>(query, new { Tipo = tipo });

            if (result.HasValue) return result.Value;

            var insertQuery = @"
                INSERT INTO Dim_Clasificacion (TipoClasificacion, Categoria, Sentimiento)
                VALUES (@Tipo, @Categoria, @Sentimiento);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.QuerySingleAsync<int>(insertQuery, new
            {
                Tipo = tipo,
                Categoria = "General",
                Sentimiento = DeterminarSentimiento(tipo)
            });
        }

        private string DeterminarSentimiento(string clasificacion)
        {
            var clasificacionLower = clasificacion.ToLower();
            if (clasificacionLower.Contains("queja") || clasificacionLower.Contains("negativ"))
                return "Negativo";
            if (clasificacionLower.Contains("elogio") || clasificacionLower.Contains("positiv"))
                return "Positivo";
            return "Neutral";
        }
    }
}