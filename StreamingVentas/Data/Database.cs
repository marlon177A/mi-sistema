using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace StreamingVentas.Data
{
    public static class Database
    {
        private static readonly string DbFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "streaming.db");

        private static readonly string ConnStr = $"Data Source={DbFile};Version=3;";

        public static SQLiteConnection GetConnection() => new SQLiteConnection(ConnStr);

        private static void EnableForeignKeys(SQLiteConnection cn)
        {
            using (var cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", cn))
                cmd.ExecuteNonQuery();
        }

        // =======================================================
        // Inicialización (archivo, tablas e inserción de catálogo)
        // =======================================================
        public static void Init()
        {
            if (!File.Exists(DbFile))
            {
                var dir = Path.GetDirectoryName(DbFile);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                SQLiteConnection.CreateFile(DbFile);
            }

            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                // Clientes
                using (var cmd = new SQLiteCommand(@"
CREATE TABLE IF NOT EXISTS Clientes(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    Telefono TEXT NOT NULL,
    PrecioTotal REAL NOT NULL,
    FechaContratacion TEXT NOT NULL,
    FechaVencimiento TEXT NOT NULL
);", cn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Relación Cliente-Plataformas
                using (var cmd = new SQLiteCommand(@"
CREATE TABLE IF NOT EXISTS ClientePlataformas(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ClienteId INTEGER NOT NULL,
    Plataforma TEXT NOT NULL,
    FOREIGN KEY(ClienteId) REFERENCES Clientes(Id) ON DELETE CASCADE
);", cn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Índice único para evitar duplicados
                using (var cmd = new SQLiteCommand(@"
CREATE UNIQUE INDEX IF NOT EXISTS ux_cliente_plataforma
ON ClientePlataformas(ClienteId, Plataforma);", cn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Catálogo de Plataformas
                using (var cmd = new SQLiteCommand(@"
CREATE TABLE IF NOT EXISTS Plataformas(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL UNIQUE,
    PrecioSugerido REAL
);", cn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Seed si está vacío
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Plataformas;", cn))
                {
                    long count = Convert.ToInt64(cmd.ExecuteScalar() ?? 0);
                    if (count == 0)
                    {
                        using (var insert = new SQLiteCommand(@"
INSERT INTO Plataformas (Nombre, PrecioSugerido) VALUES
('Netflix', NULL),
('HBO Max', NULL),
('Disney+', NULL),
('Prime Video', NULL),
('Paramount+', NULL),
('Star+', NULL),
('Spotify', NULL),
('YouTube Premium', NULL);", cn))
                        {
                            insert.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // =========================
        // CRUD de Cliente y vínculo
        // =========================

        public static long InsertCliente(string nombre, string telefono, decimal precioTotal,
                                         DateTime fechaContrat, DateTime fechaVenc)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand(@"
INSERT INTO Clientes (Nombre, Telefono, PrecioTotal, FechaContratacion, FechaVencimiento)
VALUES (@n, @t, @p, @fc, @fv);
SELECT last_insert_rowid();", cn))
                {
                    cmd.Parameters.AddWithValue("@n", nombre);
                    cmd.Parameters.AddWithValue("@t", telefono);
                    cmd.Parameters.AddWithValue("@p", precioTotal);
                    cmd.Parameters.AddWithValue("@fc", fechaContrat.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@fv", fechaVenc.ToString("yyyy-MM-dd"));

                    return Convert.ToInt64(cmd.ExecuteScalar() ?? 0);
                }
            }
        }

        // Inserta (permitirá excepción si ya existe por el índice único)
        public static void InsertPlataforma(long clienteId, string plataforma)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand(
                    "INSERT INTO ClientePlataformas (ClienteId, Plataforma) VALUES (@c, @p);", cn))
                {
                    cmd.Parameters.AddWithValue("@c", clienteId);
                    cmd.Parameters.AddWithValue("@p", plataforma);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Inserta solo si no existe (ignora duplicados)
        public static void InsertPlataformaIfNotExists(long clienteId, string plataforma)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand(
                    "INSERT OR IGNORE INTO ClientePlataformas (ClienteId, Plataforma) VALUES (@c, @p);", cn))
                {
                    cmd.Parameters.AddWithValue("@c", clienteId);
                    cmd.Parameters.AddWithValue("@p", plataforma);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateCliente(long id, string nombre, string telefono, decimal precioTotal,
                                         DateTime fechaContrat, DateTime fechaVenc)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand(@"
UPDATE Clientes
SET Nombre=@n, Telefono=@t, PrecioTotal=@p,
    FechaContratacion=@fc, FechaVencimiento=@fv
WHERE Id=@id;", cn))
                {
                    cmd.Parameters.AddWithValue("@n", nombre);
                    cmd.Parameters.AddWithValue("@t", telefono);
                    cmd.Parameters.AddWithValue("@p", precioTotal);
                    cmd.Parameters.AddWithValue("@fc", fechaContrat.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@fv", fechaVenc.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteCliente(long id)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand("DELETE FROM Clientes WHERE Id=@id;", cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ClearPlataformas(long clienteId)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand("DELETE FROM ClientePlataformas WHERE ClienteId=@c;", cn))
                {
                    cmd.Parameters.AddWithValue("@c", clienteId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // *** Implementación que te faltaba ***
        public static void DeletePlataformaCliente(long clienteId, string plataforma)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand(
                    "DELETE FROM ClientePlataformas WHERE ClienteId=@c AND Plataforma=@p;", cn))
                {
                    cmd.Parameters.AddWithValue("@c", clienteId);
                    cmd.Parameters.AddWithValue("@p", plataforma);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable GetPlataformasPorCliente(long clienteId)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var da = new SQLiteDataAdapter(@"
SELECT Id, Plataforma
FROM ClientePlataformas
WHERE ClienteId = @c
ORDER BY Id;", cn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@c", clienteId);
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // =========================
        // Listados / Búsquedas
        // =========================

        public static DataTable GetClientesConPlataformas()
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                const string sql = @"
SELECT 
    c.Id,
    c.Nombre,
    c.Telefono,
    c.PrecioTotal,
    c.FechaContratacion,
    c.FechaVencimiento,
    COALESCE(GROUP_CONCAT(cp.Plataforma, ', '), '') AS Plataformas
FROM Clientes c
LEFT JOIN ClientePlataformas cp ON cp.ClienteId = c.Id
GROUP BY c.Id, c.Nombre, c.Telefono, c.PrecioTotal, c.FechaContratacion, c.FechaVencimiento
ORDER BY c.Id DESC;";

                using (var da = new SQLiteDataAdapter(sql, cn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable FindClientes(string termino, bool porTelefono)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                string where = porTelefono ? "c.Telefono LIKE @q" : "c.Nombre LIKE @q";

                string sql = $@"
SELECT 
    c.Id,
    c.Nombre,
    c.Telefono,
    c.PrecioTotal,
    c.FechaContratacion,
    c.FechaVencimiento,
    COALESCE(GROUP_CONCAT(cp.Plataforma, ', '), '') AS Plataformas
FROM Clientes c
LEFT JOIN ClientePlataformas cp ON cp.ClienteId = c.Id
WHERE {where}
GROUP BY c.Id, c.Nombre, c.Telefono, c.PrecioTotal, c.FechaContratacion, c.FechaVencimiento
ORDER BY c.Id DESC;";

                using (var da = new SQLiteDataAdapter(sql, cn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@q", "%" + termino + "%");
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataRow GetClienteById(long id)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var da = new SQLiteDataAdapter(@"
SELECT Id, Nombre, Telefono, PrecioTotal, FechaContratacion, FechaVencimiento
FROM Clientes
WHERE Id = @id;", cn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@id", id);
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                }
            }
        }

        public static int CountClientes()
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                EnableForeignKeys(cn);

                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Clientes;", cn))
                    return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // =========================
        // Catálogo de Plataformas
        // =========================

        public static DataTable GetPlataformasCatalog()
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                using (var da = new SQLiteDataAdapter(
                    "SELECT Id, Nombre, PrecioSugerido FROM Plataformas ORDER BY Nombre;", cn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static void AddPlataforma(string nombre, decimal? precio)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                using (var cmd = new SQLiteCommand(
                    "INSERT INTO Plataformas (Nombre, PrecioSugerido) VALUES (@n, @p);", cn))
                {
                    cmd.Parameters.AddWithValue("@n", nombre);
                    if (precio.HasValue) cmd.Parameters.AddWithValue("@p", precio.Value);
                    else cmd.Parameters.AddWithValue("@p", DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdatePlataforma(long id, string nombre, decimal? precio)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                using (var cmd = new SQLiteCommand(@"
UPDATE Plataformas
SET Nombre=@n, PrecioSugerido=@p
WHERE Id=@id;", cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@n", nombre);
                    if (precio.HasValue) cmd.Parameters.AddWithValue("@p", precio.Value);
                    else cmd.Parameters.AddWithValue("@p", DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeletePlataforma(long id)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                using (var cmd = new SQLiteCommand("DELETE FROM Plataformas WHERE Id=@id;", cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static decimal GetPrecioSugerido(string plataforma)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                using (var cmd = new SQLiteCommand(
                    "SELECT COALESCE(PrecioSugerido, 0) FROM Plataformas WHERE Nombre=@n;", cn))
                {
                    cmd.Parameters.AddWithValue("@n", plataforma);
                    return Convert.ToDecimal(cmd.ExecuteScalar() ?? 0m);
                }
            }
        }
    }
}
