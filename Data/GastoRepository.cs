using ControlGastos.Models;
using MySqlConnector;

namespace ControlGastos.Data;

public sealed record ResumenGastos(IReadOnlyList<Gasto> Gastos, decimal Total);

public class GastoRepository
{
    private readonly string _connectionString;

    public GastoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'DefaultConnection'. Configúrala con 'dotnet user-secrets'.");
    }

    public async Task InicializarTablaAsync(CancellationToken ct = default)
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS gastos (
                id INT AUTO_INCREMENT PRIMARY KEY,
                descripcion VARCHAR(200) NOT NULL,
                categoria VARCHAR(50) NOT NULL,
                monto DECIMAL(10, 2) NOT NULL,
                fecha DATE NOT NULL,
                INDEX idx_gastos_categoria (categoria),
                INDEX idx_gastos_fecha (fecha)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new MySqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task<int> CrearAsync(Gasto gasto, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO gastos (descripcion, categoria, monto, fecha)
            VALUES (@descripcion, @categoria, @monto, @fecha);
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@descripcion", gasto.Descripcion.Trim());
        command.Parameters.AddWithValue("@categoria", gasto.Categoria);
        command.Parameters.AddWithValue("@monto", gasto.Monto);
        command.Parameters.AddWithValue("@fecha", gasto.Fecha.Date);

        await command.ExecuteNonQueryAsync(ct);
        gasto.Id = checked((int)command.LastInsertedId);
        return gasto.Id;
    }

    public async Task<ResumenGastos> ListarAsync(string? categoria = null, CancellationToken ct = default)
    {
        var filtrarPorCategoria = !string.IsNullOrWhiteSpace(categoria);

        var sql = filtrarPorCategoria
            ? """
              SELECT id, descripcion, categoria, monto, fecha
              FROM gastos
              WHERE categoria = @categoria
              ORDER BY fecha DESC, id DESC;
              """
            : """
              SELECT id, descripcion, categoria, monto, fecha
              FROM gastos
              ORDER BY fecha DESC, id DESC;
              """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new MySqlCommand(sql, connection);
        if (filtrarPorCategoria)
        {
            command.Parameters.AddWithValue("@categoria", categoria);
        }

        var gastos = new List<Gasto>();
        var total = 0m;

        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var gasto = MapearGasto(reader);
            gastos.Add(gasto);
            total += gasto.Monto;
        }

        return new ResumenGastos(gastos, total);
    }

    public async Task<Gasto?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, descripcion, categoria, monto, fecha
            FROM gastos
            WHERE id = @id;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? MapearGasto(reader) : null;
    }

    public async Task<bool> ActualizarAsync(Gasto gasto, CancellationToken ct = default)
    {
        const string sql = """
            UPDATE gastos
            SET descripcion = @descripcion,
                categoria = @categoria,
                monto = @monto,
                fecha = @fecha
            WHERE id = @id;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", gasto.Id);
        command.Parameters.AddWithValue("@descripcion", gasto.Descripcion.Trim());
        command.Parameters.AddWithValue("@categoria", gasto.Categoria);
        command.Parameters.AddWithValue("@monto", gasto.Monto);
        command.Parameters.AddWithValue("@fecha", gasto.Fecha.Date);

        var filasAfectadas = await command.ExecuteNonQueryAsync(ct);
        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM gastos WHERE id = @id;";

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var filasAfectadas = await command.ExecuteNonQueryAsync(ct);
        return filasAfectadas > 0;
    }

    private static Gasto MapearGasto(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Descripcion = reader.GetString("descripcion"),
        Categoria = reader.GetString("categoria"),
        Monto = reader.GetDecimal("monto"),
        Fecha = reader.GetDateTime("fecha")
    };
}
