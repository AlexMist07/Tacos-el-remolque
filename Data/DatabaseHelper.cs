// ============================================================
// Data/DatabaseHelper.cs
// Capa de acceso a datos — SQLite con System.Data.SQLite
// ============================================================
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using TacosElRemolque.Models;

namespace TacosElRemolque.Data
{
    public class DatabaseHelper
    {
        internal readonly string _connectionString;
        private const string DB_FILE = "tacos.db";

        public DatabaseHelper()
{
    string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DB_FILE);
    _connectionString = $"Data Source={dbPath};Version=3;";
    
    InicializarBaseDeDatos();
    AgregarColumnaNombreSiNoExiste();
    AgregarColumnasDeComentariosSiNoExiste();
    AgregarColumnaGrupoPlatoSiNoExiste();
    AgregarColumnaProductoPadreSiNoExiste();
    AgregarColumnaObservacionGuisoSiNoExiste();
    AgregarColumnaFolioDiaSiNoExiste(); // ✅ NUEVO
    AgregarColumnasDePagoDetalladoSiNoExiste();
}

        public void InicializarBaseDeDatos()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = @"
        PRAGMA foreign_keys = ON;
        PRAGMA journal_mode = WAL;

        CREATE TABLE IF NOT EXISTS Ordenes (
    id_orden        INTEGER PRIMARY KEY AUTOINCREMENT,
    folio_dia       INTEGER NOT NULL DEFAULT 0,
    numero_mesa     TEXT    NOT NULL,
    hora_apertura   TEXT    NOT NULL,
    hora_cierre     TEXT    NULL,
    estado          TEXT    NOT NULL DEFAULT 'Abierta',
    total           REAL    NOT NULL DEFAULT 0.0,
    descuento_promo REAL    NOT NULL DEFAULT 0.0,
    metodo_pago     TEXT    NULL,
    nombre_cliente  TEXT    NULL 
);

        CREATE TABLE IF NOT EXISTS Detalle_Orden (
            id_detalle      INTEGER PRIMARY KEY AUTOINCREMENT,
            id_orden        INTEGER NOT NULL,
            producto_nombre TEXT    NOT NULL,
            tipo_masa       TEXT    NULL,
            opcion_maiz     TEXT    NULL,
            guiso           TEXT    NULL,
            cantidad        INTEGER NOT NULL DEFAULT 1,
            precio_unitario REAL    NOT NULL,
            subtotal        REAL    NOT NULL,
            FOREIGN KEY (id_orden) REFERENCES Ordenes(id_orden)
                ON DELETE CASCADE
        );

        CREATE INDEX IF NOT EXISTS idx_ordenes_estado ON Ordenes(estado);
        CREATE INDEX IF NOT EXISTS idx_ordenes_fecha ON Ordenes(hora_apertura);
    ";

    using var cmd = new SQLiteCommand(sql, conn);
    cmd.ExecuteNonQuery();
}

        private void AgregarColumnaNombreSiNoExiste()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            try
            {
                string sql = "ALTER TABLE Ordenes ADD COLUMN nombre_cliente TEXT;";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
            catch (SQLiteException)
            {
                // La columna ya existe
            }
        }


private void AgregarColumnasDePagoDetalladoSiNoExiste()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string[] columnas = {
        "monto_recibido REAL NOT NULL DEFAULT 0.0",
        "cambio REAL NOT NULL DEFAULT 0.0",
        "monto_efectivo REAL NOT NULL DEFAULT 0.0",      // ✅ NUEVO
        "monto_tarjeta REAL NOT NULL DEFAULT 0.0",       // ✅ NUEVO
        "monto_transferencia REAL NOT NULL DEFAULT 0.0"  // ✅ NUEVO
    };

    foreach (var col in columnas)
    {
        try
        {
            string sql = $"ALTER TABLE Ordenes ADD COLUMN {col};";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
        catch (SQLiteException) { /* ya existe */ }
    }
}




        // ✅ NUEVO: Agrega columnas para comentarios si no existen
        private void AgregarColumnasDeComentariosSiNoExiste()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            
            // Agregar columna de observación a Detalle_Orden
            try
            {
                string sql1 = "ALTER TABLE Detalle_Orden ADD COLUMN observacion TEXT;";
                using var cmd1 = new SQLiteCommand(sql1, conn);
                cmd1.ExecuteNonQuery();
            }
            catch (SQLiteException)
            {
                // La columna ya existe
            }
            
            // Agregar columna de nota global a Ordenes
            try
            {
                string sql2 = "ALTER TABLE Ordenes ADD COLUMN nota_global TEXT;";
                using var cmd2 = new SQLiteCommand(sql2, conn);
                cmd2.ExecuteNonQuery();
            }
            catch (SQLiteException)
            {
                // La columna ya existe
            }
        }
private void AgregarColumnaGrupoPlatoSiNoExiste()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
    try
    {
        string sql = "ALTER TABLE Detalle_Orden ADD COLUMN grupo_plato INTEGER;";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
    catch (SQLiteException)
    {
        // La columna ya existe
    }
}

private void AgregarColumnaProductoPadreSiNoExiste()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
    try
    {
        string sql = "ALTER TABLE Detalle_Orden ADD COLUMN producto_padre_id INTEGER;";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
    catch (SQLiteException)
    {
        // La columna ya existe, no hacemos nada
    }
}
        

        // ✅ MODIFICADO: Incluye campo observacion
        public void AgregarDetalle(DetalleOrden detalle)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    using var transaction = conn.BeginTransaction();
    try
    {
        string insertSql = @"
            INSERT INTO Detalle_Orden
                (id_orden, producto_nombre, tipo_masa, opcion_maiz,
                 guiso, cantidad, precio_unitario, subtotal, observacion, grupo_plato, producto_padre_id, observacion_guiso)
            VALUES
                (@idOrden, @nombre, @masa, @opcionMaiz,
                 @guiso, @cantidad, @precio, @subtotal, @observacion, @grupoPlato, @productoPadreId, @observacionGuiso);
        ";

        using var cmdInsert = new SQLiteCommand(insertSql, conn, transaction);
        cmdInsert.Parameters.AddWithValue("@idOrden",     detalle.IdOrden);
        cmdInsert.Parameters.AddWithValue("@nombre",      detalle.ProductoNombre);
        cmdInsert.Parameters.AddWithValue("@masa",        (object?)detalle.TipoMasa    ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@opcionMaiz",  (object?)detalle.OpcionMaiz  ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@guiso",       (object?)detalle.Guiso       ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@cantidad",    detalle.Cantidad);
        cmdInsert.Parameters.AddWithValue("@precio",      detalle.PrecioUnitario);
        cmdInsert.Parameters.AddWithValue("@subtotal",    detalle.Subtotal);
        cmdInsert.Parameters.AddWithValue("@observacion", (object?)detalle.Observacion ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@grupoPlato",  (object?)detalle.GrupoPlato  ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@productoPadreId", (object?)detalle.ProductoPadreId ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@observacionGuiso", (object?)detalle.ObservacionGuiso ?? DBNull.Value);
        cmdInsert.ExecuteNonQuery();

        ActualizarTotalOrden(conn, transaction, detalle.IdOrden);
        transaction.Commit();
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}

        public void EliminarDetalle(int idDetalle, int idOrden)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction();
            try
            {
                string deleteSql = "DELETE FROM Detalle_Orden WHERE id_detalle = @id;";
                using var cmd = new SQLiteCommand(deleteSql, conn, transaction);
                cmd.Parameters.AddWithValue("@id", idDetalle);
                cmd.ExecuteNonQuery();

                ActualizarTotalOrden(conn, transaction, idOrden);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void CobrarOrden(int idOrden, decimal totalFinal, decimal descuento, string metodoPago,
                 decimal montoRecibido = 0m, decimal cambio = 0m,
                 decimal montoEfectivo = 0m, decimal montoTarjeta = 0m, decimal montoTransferencia = 0m)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = @"
        UPDATE Ordenes
        SET estado          = 'Pagada',
            hora_cierre     = @hora,
            total           = @total,
            descuento_promo = @descuento,
            metodo_pago     = @metodo,
            monto_recibido  = @montoRecibido,
            cambio          = @cambio,
            monto_efectivo  = @montoEfectivo,
            monto_tarjeta   = @montoTarjeta,
            monto_transferencia = @montoTransferencia
        WHERE id_orden = @id;
    ";

    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@id",             idOrden);
    cmd.Parameters.AddWithValue("@hora",           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
    cmd.Parameters.AddWithValue("@total",          totalFinal);
    cmd.Parameters.AddWithValue("@descuento",      descuento);
    cmd.Parameters.AddWithValue("@metodo",         metodoPago);
    cmd.Parameters.AddWithValue("@montoRecibido",  montoRecibido);
    cmd.Parameters.AddWithValue("@cambio",         cambio);
    cmd.Parameters.AddWithValue("@montoEfectivo",  montoEfectivo);
    cmd.Parameters.AddWithValue("@montoTarjeta",   montoTarjeta);
    cmd.Parameters.AddWithValue("@montoTransferencia", montoTransferencia);
    cmd.ExecuteNonQuery();
}


public (decimal MontoRecibido, decimal Cambio, decimal MontoEfectivo, decimal MontoTarjeta, decimal MontoTransferencia)
    ObtenerPagoDetalladoDeOrden(int idOrden)
{
    try
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        string sql = @"SELECT monto_recibido, cambio, monto_efectivo, monto_tarjeta, monto_transferencia
                       FROM Ordenes WHERE id_orden = @id LIMIT 1;";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idOrden);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return (reader.GetDecimal(0), reader.GetDecimal(1), reader.GetDecimal(2), reader.GetDecimal(3), reader.GetDecimal(4));
        return (0m, 0m, 0m, 0m, 0m);
    }
    catch
    {
        return (0m, 0m, 0m, 0m, 0m);
    }
}

        public void CancelarOrden(int idOrden)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            string sql = "UPDATE Ordenes SET estado = 'Cancelada', hora_cierre = @hora WHERE id_orden = @id;";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id",   idOrden);
            cmd.Parameters.AddWithValue("@hora", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.ExecuteNonQuery();
        }

        public List<Orden> ObtenerOrdenesAbiertas()
        {
            var ordenes = new List<Orden>();
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id_orden, numero_mesa, hora_apertura, total FROM Ordenes WHERE estado = 'Abierta' ORDER BY hora_apertura ASC;";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                ordenes.Add(new Orden {
                    IdOrden      = reader.GetInt32(0),
                    NumeroMesa   = reader.GetString(1),
                    HoraApertura = DateTime.Parse(reader.GetString(2)),
                    Total        = reader.GetDecimal(3)
                });
            }
            return ordenes;
        }

        // ✅ MODIFICADO: Incluye campo observacion
        public List<DetalleOrden> ObtenerDetallesDeOrden(int idOrden)
{
    var detalles = new List<DetalleOrden>();
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = @"SELECT id_detalle, producto_nombre, tipo_masa, opcion_maiz, 
                          guiso, cantidad, precio_unitario, subtotal, observacion, grupo_plato, producto_padre_id, observacion_guiso
                   FROM Detalle_Orden WHERE id_orden = @idOrden ORDER BY grupo_plato, id_detalle ASC;";

    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@idOrden", idOrden);
    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        detalles.Add(new DetalleOrden {
            IdDetalle      = reader.IsDBNull(0) ? null : reader.GetInt32(0),
            IdOrden        = idOrden,
            ProductoNombre = reader.GetString(1),
            TipoMasa       = reader.IsDBNull(2) ? null : reader.GetString(2),
            OpcionMaiz     = reader.IsDBNull(3) ? null : reader.GetString(3),
            Guiso          = reader.IsDBNull(4) ? null : reader.GetString(4),
            Cantidad       = reader.GetInt32(5),
            PrecioUnitario = reader.GetDecimal(6),
            Subtotal       = reader.GetDecimal(7),
            Observacion    = reader.IsDBNull(8) ? null : reader.GetString(8),
            GrupoPlato     = reader.IsDBNull(9) ? null : reader.GetInt32(9),
            ProductoPadreId = reader.IsDBNull(10) ? null : reader.GetInt32(10),
            ObservacionGuiso = reader.IsDBNull(11) ? null : reader.GetString(11)
        });
    }
    return detalles;
}

        public (decimal TotalNeto, int NumOrdenes, decimal TotalDescuentos) ObtenerVentasDelDia(DateTime fecha)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            string sql = @"SELECT COALESCE(SUM(total), 0.0), COUNT(*), COALESCE(SUM(descuento_promo), 0.0) 
                           FROM Ordenes WHERE estado = 'Pagada' AND DATE(hora_cierre) = DATE(@fecha);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
                return (reader.GetDecimal(0), reader.GetInt32(1), reader.GetDecimal(2));

            return (0m, 0, 0m);
        }

public int ObtenerSiguienteFolioDelDia()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
 
    // ✅ CAMBIO CLAVE: Usar DateTime.Today en lugar de DATE('now')
    // Esto asegura que siempre use la fecha local del sistema
    string fechaHoy = DateTime.Today.ToString("yyyy-MM-dd");
 
    string sql = @"
        SELECT COALESCE(MAX(folio_dia), 0) 
        FROM Ordenes 
        WHERE DATE(hora_apertura) = DATE(@fechaHoy)
        AND estado != 'Cancelada';
    ";
 
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@fechaHoy", fechaHoy);
    
    int maxFolio = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
    
    // ✅ Si no hay órdenes, empezar en 1
    return maxFolio + 1;
}

public int AbrirOrden(string numeroMesa)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
 
    int siguienteFolio = ObtenerSiguienteFolioDelDia();
 
    string sql = @"
        INSERT INTO Ordenes (folio_dia, numero_mesa, hora_apertura, estado, total)
        VALUES (@folio, @mesa, @hora, 'Abierta', 0.0);
        SELECT last_insert_rowid();
    ";
 
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@folio", siguienteFolio);
    cmd.Parameters.AddWithValue("@mesa", numeroMesa);
    cmd.Parameters.AddWithValue("@hora", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
 
    return Convert.ToInt32(cmd.ExecuteScalar());
}
public void ReordenarFoliosDelDia()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
 
    // ✅ Usar DateTime.Today para asegurar que es hoy
    string fechaHoy = DateTime.Today.ToString("yyyy-MM-dd");
 
    using var transaction = conn.BeginTransaction();
    try
    {
        // ✅ Obtener todas las órdenes del día (no canceladas) ordenadas por ID
        string selectSql = @"
            SELECT id_orden 
            FROM Ordenes 
            WHERE DATE(hora_apertura) = DATE(@fechaHoy)
            AND estado != 'Cancelada'
            ORDER BY id_orden ASC;
        ";
 
        using var cmdSelect = new SQLiteCommand(selectSql, conn, transaction);
        cmdSelect.Parameters.AddWithValue("@fechaHoy", fechaHoy);
        using var reader = cmdSelect.ExecuteReader();
 
        int nuevoFolio = 1;
        while (reader.Read())
        {
            int idOrden = reader.GetInt32(0);
            
            // ✅ Actualizar el folio con el número consecutivo
            string updateSql = "UPDATE Ordenes SET folio_dia = @folio WHERE id_orden = @id;";
            using var cmdUpdate = new SQLiteCommand(updateSql, conn, transaction);
            cmdUpdate.Parameters.AddWithValue("@folio", nuevoFolio);
            cmdUpdate.Parameters.AddWithValue("@id", idOrden);
            cmdUpdate.ExecuteNonQuery();
            
            nuevoFolio++;
        }
 
        transaction.Commit();
        System.Diagnostics.Debug.WriteLine($"✅ Folios reordenados para {fechaHoy}");
    }
    catch (Exception ex)
    {
        transaction.Rollback();
        System.Diagnostics.Debug.WriteLine($"❌ Error al reordenar folios: {ex.Message}");
        throw;
    }
}

private void AgregarColumnaFolioDiaSiNoExiste()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
    try
    {
        string sql = "ALTER TABLE Ordenes ADD COLUMN folio_dia INTEGER NOT NULL DEFAULT 0;";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();

        // ✅ Actualizar los registros existentes con un folio
        string updateSql = @"
            UPDATE Ordenes 
            SET folio_dia = (
                SELECT COUNT(*) 
                FROM Ordenes o2 
                WHERE o2.id_orden <= Ordenes.id_orden 
                AND DATE(o2.hora_apertura) = DATE(Ordenes.hora_apertura)
            );
        ";
        using var updateCmd = new SQLiteCommand(updateSql, conn);
        updateCmd.ExecuteNonQuery();
    }
    catch (SQLiteException)
    {
        // La columna ya existe
    }
}
        public List<Orden> ObtenerHistorialCompletoVentas(DateTime fecha)
        {
            var ordenesHistoricas = new List<Orden>();
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            string sql = @"SELECT id_orden, numero_mesa, hora_apertura, total, descuento_promo 
                           FROM Ordenes WHERE estado = 'Pagada' AND DATE(hora_cierre) = DATE(@fecha);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                ordenesHistoricas.Add(new Orden {
                    IdOrden        = reader.GetInt32(0),
                    NumeroMesa     = reader.GetString(1),
                    HoraApertura   = DateTime.Parse(reader.GetString(2)),
                    Total          = reader.GetDecimal(3),
                    DescuentoPromo = reader.GetDecimal(4)
                });
            }
            return ordenesHistoricas;
        }

        private static void ActualizarTotalOrden(SQLiteConnection conn, SQLiteTransaction tx, int idOrden)
        {
            string sql = "UPDATE Ordenes SET total = (SELECT COALESCE(SUM(subtotal), 0.0) FROM Detalle_Orden WHERE id_orden = @id) WHERE id_orden = @id;";
            using var cmd = new SQLiteCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@id", idOrden);
            cmd.ExecuteNonQuery();
        }

        public DataTable ObtenerDetallesEspecificosDeOrden(int idOrden)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
    
    string sql = @"
        SELECT 
            id_detalle AS IdDetalle,
            producto_nombre AS Producto,
            COALESCE(tipo_masa, '') AS Masa,
            COALESCE(guiso, '') AS Guiso,
            cantidad AS Cant,
            precio_unitario AS [Precio U.],
            subtotal AS [Subtotal ($)],
            COALESCE(observacion, '') AS Observacion,
            COALESCE(grupo_plato, 0) AS GrupoPlato,
            COALESCE(observacion_guiso, '') AS ObservacionGuiso,
            COALESCE(producto_padre_id, 0) AS ProductoPadreId
        FROM Detalle_Orden 
        WHERE id_orden = @idOrden 
        ORDER BY grupo_plato, id_detalle ASC;
    ";

    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@idOrden", idOrden);
    using var adapter = new SQLiteDataAdapter(cmd);
    var dt = new DataTable();
    adapter.Fill(dt);
    return dt;
}
// Actualizar observación del producto
public void ActualizarObservacion(int idDetalle, string observacion)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = "UPDATE Detalle_Orden SET observacion = @obs WHERE id_detalle = @id;";
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@id", idDetalle);
    cmd.Parameters.AddWithValue("@obs", (object?)observacion ?? DBNull.Value);
    cmd.ExecuteNonQuery();
}

// ✅ Actualizar observación del guiso
public void ActualizarObservacionGuiso(int idDetalle, string observacion)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = "UPDATE Detalle_Orden SET observacion_guiso = @obs WHERE id_detalle = @id;";
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@id", idDetalle);
    cmd.Parameters.AddWithValue("@obs", (object?)observacion ?? DBNull.Value);
    cmd.ExecuteNonQuery();
}
private void AgregarColumnaObservacionGuisoSiNoExiste()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
    try
    {
        string sql = "ALTER TABLE Detalle_Orden ADD COLUMN observacion_guiso TEXT;";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
    catch (SQLiteException)
    {
        // La columna ya existe, no hacemos nada
    }
}
        public string ObtenerMetodoPagoDeOrden(int idOrden)
        {
            try
            {
                using var conn = new SQLiteConnection(_connectionString);
                conn.Open();
                string sql = "SELECT metodo_pago FROM Ordenes WHERE id_orden = @id LIMIT 1;";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", idOrden);
                object? res = cmd.ExecuteScalar();
                return res?.ToString() ?? "EFECTIVO";
            }
            catch
            {
                return "EFECTIVO";
            }
        }

        // ✅ MODIFICADO: Incluye nota_global
        public DataTable ObtenerHistorialDelDia()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
 
    // ✅ Usar DateTime.Today
    string fechaHoy = DateTime.Today.ToString("yyyy-MM-dd");
 
    string sql = @"
        SELECT 
            folio_dia     AS [Folio],
            numero_mesa   AS [Mesa / Servicio],
            hora_apertura AS [Hora],
            estado        AS [Estatus],
            total         AS [Total ($)],
            nota_global   AS [Nota]
        FROM Ordenes
        WHERE DATE(hora_apertura) = DATE(@fechaHoy)
        AND estado != 'Cancelada'
        ORDER BY folio_dia ASC;
    ";
 
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@fechaHoy", fechaHoy);
    using var adapter = new SQLiteDataAdapter(cmd);
    var dt = new DataTable();
    adapter.Fill(dt);
    return dt;
}
// ===== SEGUIMIENTO DE IMPRESIONES =====
public void InicializarTablaImpresiones()
{
    try
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(@"
            CREATE TABLE IF NOT EXISTS Impresiones_Orden (
                id_orden          INTEGER PRIMARY KEY,
                cantidad          INTEGER NOT NULL DEFAULT 0,
                primera_impresion TEXT    NOT NULL,
                avisada           INTEGER NOT NULL DEFAULT 0,
                fecha             TEXT    NOT NULL
            );", conn);
        cmd.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Error creando tabla de impresiones: {ex.Message}");
    }
}

public void PurgarImpresionesAnteriores()
{
    try
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand("DELETE FROM Impresiones_Orden WHERE fecha <> @hoy;", conn);
        cmd.Parameters.AddWithValue("@hoy", DateTime.Today.ToString("yyyy-MM-dd"));
        cmd.ExecuteNonQuery();

    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Error purgando impresiones: {ex.Message}");
    }
}

public List<(int IdOrden, int Cantidad, DateTime Primera, bool Avisada)> ObtenerImpresionesDelDia()
{
    var lista = new List<(int, int, DateTime, bool)>();
    try
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(
            "SELECT id_orden, cantidad, primera_impresion, avisada FROM Impresiones_Orden WHERE fecha = @hoy;", conn);
        cmd.Parameters.AddWithValue("@hoy", DateTime.Today.ToString("yyyy-MM-dd"));
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            lista.Add((
                rd.GetInt32(0),
                rd.GetInt32(1),
                DateTime.Parse(rd.GetString(2),
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.RoundtripKind),
                rd.GetInt32(3) == 1));
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Error cargando impresiones: {ex.Message}");

    }
    return lista;
}

public void GuardarImpresion(int idOrden, int cantidad, DateTime primera, bool avisada)
{
    try
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(@"
            INSERT OR REPLACE INTO Impresiones_Orden
                (id_orden, cantidad, primera_impresion, avisada, fecha)
            VALUES (@id, @cant, @pi, @av, @fecha);", conn);
        cmd.Parameters.AddWithValue("@id", idOrden);
        cmd.Parameters.AddWithValue("@cant", cantidad);
        cmd.Parameters.AddWithValue("@pi", primera.ToString("o"));
        cmd.Parameters.AddWithValue("@av", avisada ? 1 : 0);
        cmd.Parameters.AddWithValue("@fecha", primera.ToString("yyyy-MM-dd"));
        cmd.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Error guardando impresión: {ex.Message}");
    }
}

public void EliminarImpresion(int idOrden)
{
    try
    {
        using var conn = new SQLiteConnection(_connectionString);

        conn.Open();
        using var cmd = new SQLiteCommand("DELETE FROM Impresiones_Orden WHERE id_orden = @id;", conn);
        cmd.Parameters.AddWithValue("@id", idOrden);
        cmd.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Error eliminando impresión: {ex.Message}");
    }
}


        // ✅ NUEVO: Actualiza la observación de un detalle
        public void ActualizarObservacionDetalle(int idDetalle, string observacion)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            string sql = "UPDATE Detalle_Orden SET observacion = @obs WHERE id_detalle = @id;";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idDetalle);
            cmd.Parameters.AddWithValue("@obs", (object?)observacion ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public int ObtenerIdOrdenPorFolio(int folio)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
 
    // ✅ Usar DateTime.Today
    string fechaHoy = DateTime.Today.ToString("yyyy-MM-dd");
 
    string sql = @"
        SELECT id_orden 
        FROM Ordenes 
        WHERE folio_dia = @folio 
        AND DATE(hora_apertura) = DATE(@fechaHoy)
        AND estado != 'Cancelada';
    ";
 
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@folio", folio);
    cmd.Parameters.AddWithValue("@fechaHoy", fechaHoy);
    object? result = cmd.ExecuteScalar();
    
    return result != null ? Convert.ToInt32(result) : 0;
}
private void AgregarColumnaNotaGlobalSiNoExiste()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
    try
    {
        string sql = "ALTER TABLE Ordenes ADD COLUMN nota_global TEXT;";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
    catch (SQLiteException)
    {
        // La columna ya existe, no hacemos nada
    }
}
        // ✅ NUEVO: Actualiza la nota global de una orden
        public void ActualizarNotaGlobal(int idOrden, string nota)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            string sql = "UPDATE Ordenes SET nota_global = @nota WHERE id_orden = @id;";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idOrden);
            cmd.Parameters.AddWithValue("@nota", (object?)nota ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        // ✅ NUEVO: Obtiene la nota global de una orden
        public string ObtenerNotaGlobal(int idOrden)
        {
            try
            {
                using var conn = new SQLiteConnection(_connectionString);
                conn.Open();
                string sql = "SELECT nota_global FROM Ordenes WHERE id_orden = @id LIMIT 1;";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", idOrden);
                object? res = cmd.ExecuteScalar();
                return res?.ToString() ?? "";
            }
            catch
            {
                return "";
            }
        }

        // ✅ NUEVO: Obtiene el total de envíos del día
        public decimal ObtenerTotalEnviosDelDia(DateTime fecha)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            string sql = @"
                SELECT COALESCE(SUM(d.subtotal), 0.0)
                FROM Detalle_Orden d
                INNER JOIN Ordenes o ON d.id_orden = o.id_orden
                WHERE o.estado = 'Pagada' 
                AND DATE(o.hora_cierre) = DATE(@fecha)
                AND LOWER(d.producto_nombre) LIKE '%cargo por envío%';
            ";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
        // ============================================================
// MÉTODOS PARA REPORTE DE EXCEL
// ============================================================

public DataTable ObtenerDetalleCompletoVentas(DateTime fecha)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = @"
        SELECT 
            o.folio_dia AS Folio,
            o.numero_mesa AS Servicio,
            o.hora_apertura AS Hora,
            o.hora_cierre AS Cierre,
            o.total AS Total,
            o.metodo_pago AS MetodoPago,
            CASE
                WHEN o.numero_mesa LIKE 'Llevar - %' THEN SUBSTR(o.numero_mesa, 10)
                WHEN o.numero_mesa LIKE 'Dom - %'    THEN SUBSTR(o.numero_mesa, 7)
                ELSE o.numero_mesa
            END AS Cliente,
            o.nota_global AS Nota
        FROM Ordenes o
        WHERE o.estado = 'Pagada' 
        AND DATE(o.hora_cierre) = DATE(@fecha)
        ORDER BY o.folio_dia ASC;
    ";

    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));
    using var adapter = new SQLiteDataAdapter(cmd);
    var dt = new DataTable();
    adapter.Fill(dt);
    return dt;
}


public DataTable ObtenerProductosMasVendidos(DateTime fecha, int top = 10)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = @"
        SELECT 
            d.producto_nombre AS ProductoNombre,
            d.cantidad AS Cantidad,
            d.subtotal AS Subtotal,
            o.id_orden AS IdOrden
        FROM Detalle_Orden d
        INNER JOIN Ordenes o ON d.id_orden = o.id_orden
        WHERE o.estado = 'Pagada' 
        AND DATE(o.hora_cierre) = DATE(@fecha)
        AND d.producto_nombre NOT LIKE '%└>%'
        AND d.producto_nombre NOT LIKE '%Cargo por Envío%';
    ";

    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));
    using var adapter = new SQLiteDataAdapter(cmd);
    var dtRaw = new DataTable();
    adapter.Fill(dtRaw);

    // ============================================================
    // AGRUPAR EN C# DISTINGUIENDO PRODUCTO + TIPO DE MASA/TORTILLA
    // ============================================================
    var productosDict = new Dictionary<string, (int Cantidad, decimal Total, HashSet<int> Ordenes)>();

    foreach (DataRow row in dtRaw.Rows)
    {
        string productoNombre = row["ProductoNombre"].ToString() ?? "";
        int cantidad = Convert.ToInt32(row["Cantidad"]);
        decimal subtotal = Convert.ToDecimal(row["Subtotal"]);
        int idOrden = Convert.ToInt32(row["IdOrden"]);

        string[] lineas = productoNombre.Split('\n');
        string nombreBase = lineas[0].Trim();
        string claveProducto = nombreBase;

        if (lineas.Length > 1)
        {
            string segunda = lineas[1].Trim();
            // La 2da línea es tipo de masa/tortilla si viene entre paréntesis
            // y NO es una línea de guiso (los guisos siempre traen "pzas")
            if (segunda.StartsWith("(") && segunda.EndsWith(")") && !segunda.Contains("pzas"))
            {
                claveProducto = $"{nombreBase} {segunda}";
            }
        }

        if (productosDict.TryGetValue(claveProducto, out var existente))
        {
            existente.Ordenes.Add(idOrden);
            productosDict[claveProducto] = (existente.Cantidad + cantidad, existente.Total + subtotal, existente.Ordenes);
        }
        else
        {
            productosDict[claveProducto] = (cantidad, subtotal, new HashSet<int> { idOrden });
        }
    }

    DataTable resultado = new DataTable();
    resultado.Columns.Add("Producto", typeof(string));
    resultado.Columns.Add("CantidadTotal", typeof(int));
    resultado.Columns.Add("TotalVendido", typeof(decimal));
    resultado.Columns.Add("NumeroOrdenes", typeof(int));

    foreach (var item in productosDict.OrderByDescending(x => x.Value.Cantidad).Take(top))
    {
        resultado.Rows.Add(item.Key, item.Value.Cantidad, item.Value.Total, item.Value.Ordenes.Count);
    }

    return resultado;
}
public DataTable ObtenerGuisosMasVendidos(DateTime fecha, int top = 10)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    // ✅ Obtener productos que contienen guisos (con salto de línea)
    string sql = @"
        SELECT 
            d.producto_nombre AS ProductoNombre,
            d.cantidad AS CantidadProducto,
            o.id_orden AS IdOrden
        FROM Detalle_Orden d
        INNER JOIN Ordenes o ON d.id_orden = o.id_orden
        WHERE o.estado = 'Pagada' 
        AND DATE(o.hora_cierre) = DATE(@fecha)
        AND d.producto_nombre NOT LIKE '%└>%'
        AND d.producto_nombre NOT LIKE '%Cargo por Envío%'
        AND d.producto_nombre LIKE '%' || CHAR(10) || '%'
    ";

    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));
    using var adapter = new SQLiteDataAdapter(cmd);
    var dt = new DataTable();
    adapter.Fill(dt);

    // ============================================================
    // PROCESAR EN C#: Extraer guisos de ProductoNombre
    // ============================================================
    var guisosDict = new Dictionary<string, (int CantidadTotal, HashSet<int> Ordenes)>();

    foreach (DataRow row in dt.Rows)
    {
        string productoNombre = row["ProductoNombre"].ToString() ?? "";
        int ordenId = Convert.ToInt32(row["IdOrden"]);

        // Extraer líneas de guisos (después del primer salto de línea)
        if (productoNombre.Contains("\n"))
        {
            string[] lineas = productoNombre.Split('\n');
            
            for (int i = 1; i < lineas.Length; i++)
            {
                string guisoLinea = lineas[i].Trim();
                if (!string.IsNullOrEmpty(guisoLinea))
                {
                    // ✅ EXTRAER LA CANTIDAD DEL GUISO (ej: "Asado (2 pzas)" → 2)
                    int cantidadGuiso = 1; // Valor por defecto
                    string guisoLimpio = guisoLinea;
                    
                    if (guisoLinea.Contains(" ("))
                    {
                        int start = guisoLinea.IndexOf("(") + 1;
                        int end = guisoLinea.IndexOf(" pzas");
                        if (start > 0 && end > start)
                        {
                            string numeroStr = guisoLinea.Substring(start, end - start);
                            if (int.TryParse(numeroStr, out cantidadGuiso))
                            {
                                guisoLimpio = guisoLinea.Substring(0, guisoLinea.IndexOf(" (")).Trim();
                            }
                        }
                    }
                    
                    // ✅ AGREGAR AL DICCIONARIO
                    if (guisosDict.ContainsKey(guisoLimpio))
                    {
                        var existing = guisosDict[guisoLimpio];
                        existing.Ordenes.Add(ordenId);
                        guisosDict[guisoLimpio] = (existing.CantidadTotal + cantidadGuiso, existing.Ordenes);
                    }
                    else
                    {
                        var ordenesSet = new HashSet<int> { ordenId };
                        guisosDict[guisoLimpio] = (cantidadGuiso, ordenesSet);
                    }
                }
            }
        }
    }

    // ============================================================
    // CONVERTIR A DATATABLE
    // ============================================================
    DataTable resultado = new DataTable();
    resultado.Columns.Add("Guiso", typeof(string));
    resultado.Columns.Add("Cantidad Total", typeof(int));
    resultado.Columns.Add("Número de Órdenes", typeof(int));

    foreach (var item in guisosDict.OrderByDescending(x => x.Value.CantidadTotal).Take(top))
    {
        resultado.Rows.Add(
            item.Key, 
            item.Value.CantidadTotal, 
            item.Value.Ordenes.Count
        );
    }

    return resultado;
}
        // ============================================================
// OBTENER VENTAS DEL DÍA POR MÉTODO DE PAGO
// ============================================================
public (decimal Efectivo, decimal Tarjeta, decimal Transferencia, decimal Otros) ObtenerVentasPorMetodoPago(DateTime fecha)
{
    decimal ef = 0, ta = 0, tr = 0, ot = 0;

    string sql = @"SELECT metodo_pago, total FROM Ordenes
                   WHERE estado = 'Pagada'
                   AND DATE(hora_cierre) = DATE(@fecha);";

    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));

    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        string? metodo = reader.IsDBNull(0) ? null : reader.GetString(0);
        decimal total = reader.GetDecimal(1);
        var (e, t, tr2, o) = ParsearMetodoPago(metodo, total);
        ef += e; ta += t; tr += tr2; ot += o;
    }

    return (ef, ta, tr, ot);
}

private static readonly System.Text.RegularExpressions.Regex _regexMontoPago =
    new(@"(Efectivo|Tarjeta|Transfer\.?(?:encia)?)\D{0,5}\$?\s*([\d]+(?:[.,]\d{1,2})?)",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase);

private (decimal efectivo, decimal tarjeta, decimal transferencia, decimal otros)
    ParsearMetodoPago(string? metodoPago, decimal totalOrden)
{
    decimal ef = 0, ta = 0, tr = 0, ot = 0;

    if (string.IsNullOrWhiteSpace(metodoPago))
    {
        ef = totalOrden;
        return (ef, ta, tr, ot);
    }

    var matches = _regexMontoPago.Matches(metodoPago);

    if (matches.Count == 0)
    {
        // Pago simple sin montos explícitos: "Efectivo", "Tarjeta", etc.
        string m = metodoPago.Trim().ToLower();
        if (m.Contains("efectivo")) ef = totalOrden;
        else if (m.Contains("tarjeta")) ta = totalOrden;
        else if (m.Contains("transfer")) tr = totalOrden;
        else ot = totalOrden;
        return (ef, ta, tr, ot);
    }

    foreach (System.Text.RegularExpressions.Match match in matches)
    {
        string tipo = match.Groups[1].Value.ToLower();
        string montoStr = match.Groups[2].Value.Replace(",", "");
        if (!decimal.TryParse(montoStr, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out decimal monto))
            continue;

        if (tipo.Contains("efectivo")) ef += monto;
        else if (tipo.Contains("tarjeta")) ta += monto;
        else if (tipo.Contains("transfer")) tr += monto;
    }

    return (ef, ta, tr, ot);
}
public void ActualizarGrupoPlato(int idDetalle, int? grupoPlato)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = "UPDATE Detalle_Orden SET grupo_plato = @grupo WHERE id_detalle = @id;";
    using var cmd = new SQLiteCommand(sql, conn);
    cmd.Parameters.AddWithValue("@id", idDetalle);
    
    if (grupoPlato.HasValue)
        cmd.Parameters.AddWithValue("@grupo", grupoPlato.Value);
    else
        cmd.Parameters.AddWithValue("@grupo", DBNull.Value);
    
    cmd.ExecuteNonQuery();
}

public int ObtenerUltimoIdDetalle()
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    string sql = "SELECT last_insert_rowid();";
    using var cmd = new SQLiteCommand(sql, conn);
    return Convert.ToInt32(cmd.ExecuteScalar());
}

// ============================================================
// MÉTODO CORREGIDO: Agregar detalle con múltiples guisos
// (Cada guiso aparece en una línea separada, como en Orden Maíz)
// ============================================================
public void AgregarDetalleConMultiplesGuisos(int idOrden, string productoNombre, 
    string? tipoMasa, string? opcionMaiz, 
    List<string> guisos, int cantidad, decimal precioUnitario, 
    string? observacion = null)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    using var transaction = conn.BeginTransaction();
    try
    {
        // ============================================================
        // 1. CONSTRUIR EL NOMBRE DEL PRODUCTO PRINCIPAL
        // ============================================================
        string nombreCompleto = productoNombre;
        
        if (!string.IsNullOrEmpty(tipoMasa))
            nombreCompleto += $"\n({tipoMasa})";
            
        if (!string.IsNullOrEmpty(opcionMaiz))
            nombreCompleto += (nombreCompleto.Contains("\n") ? " - " : "\n") + opcionMaiz;

        // ============================================================
        // 2. AGREGAR LOS GUISOS COMO LÍNEAS SEPARADAS
        // ============================================================
        if (guisos != null && guisos.Count > 0)
        {
            if (guisos.Count == 1)
            {
                // Un solo guiso
                nombreCompleto += $"\n{guisos[0]} ({cantidad} pzas)";
            }
            else
            {
                // Múltiples guisos - cada uno en su propia línea
                int pzasPorGuiso = cantidad / guisos.Count;
                if (pzasPorGuiso < 1) pzasPorGuiso = 1;
                
                // Agregar el encabezado "MITAD" o la distribución
                if (guisos.Count == 2)
                {
                    // Para 2 guisos: "MITAD X / MITAD Y" en una línea
                    // O mejor: cada guiso en su propia línea
                    nombreCompleto += $"\nMITAD {guisos[0]} ({pzasPorGuiso} pzas)";
                    nombreCompleto += $"\nMITAD {guisos[1]} ({pzasPorGuiso} pzas)";
                }
                else
                {
                    // Para más de 2 guisos
                    foreach (var guiso in guisos)
                    {
                        nombreCompleto += $"\n{guiso} ({pzasPorGuiso} pzas)";
                    }
                }
            }
        }

        decimal subtotal = precioUnitario * cantidad;

        // ============================================================
        // 3. INSERTAR SOLO UN REGISTRO (el producto con los guisos en el nombre)
        // ============================================================
        string insertSql = @"
            INSERT INTO Detalle_Orden
                (id_orden, producto_nombre, tipo_masa, opcion_maiz,
                 guiso, cantidad, precio_unitario, subtotal, observacion, grupo_plato, producto_padre_id, observacion_guiso)
            VALUES
                (@idOrden, @nombre, @masa, @opcionMaiz,
                 @guiso, @cantidad, @precio, @subtotal, @observacion, @grupoPlato, @productoPadreId, @observacionGuiso);
        ";

        using var cmdInsert = new SQLiteCommand(insertSql, conn, transaction);
        cmdInsert.Parameters.AddWithValue("@idOrden", idOrden);
        cmdInsert.Parameters.AddWithValue("@nombre", nombreCompleto);
        cmdInsert.Parameters.AddWithValue("@masa", (object?)tipoMasa ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@opcionMaiz", (object?)opcionMaiz ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@guiso", DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@cantidad", cantidad);
        cmdInsert.Parameters.AddWithValue("@precio", precioUnitario);
        cmdInsert.Parameters.AddWithValue("@subtotal", subtotal);
        cmdInsert.Parameters.AddWithValue("@observacion", (object?)observacion ?? DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@grupoPlato", DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@productoPadreId", DBNull.Value);
        cmdInsert.Parameters.AddWithValue("@observacionGuiso", DBNull.Value);
        cmdInsert.ExecuteNonQuery();

        ActualizarTotalOrden(conn, transaction, idOrden);
        transaction.Commit();
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}

// ============================================================
// ELIMINAR ORDEN COMPLETA (con todos sus detalles)
// ============================================================
public bool EliminarOrdenCompleta(int idOrden)
{
    using var conn = new SQLiteConnection(_connectionString);
    conn.Open();

    using var transaction = conn.BeginTransaction();
    try
    {
        // 1. Eliminar los detalles
        string deleteDetalles = "DELETE FROM Detalle_Orden WHERE id_orden = @id;";
        using var cmdDetalles = new SQLiteCommand(deleteDetalles, conn, transaction);
        cmdDetalles.Parameters.AddWithValue("@id", idOrden);
        cmdDetalles.ExecuteNonQuery();

        // 2. Eliminar la orden
        string deleteOrden = "DELETE FROM Ordenes WHERE id_orden = @id;";
        using var cmdOrden = new SQLiteCommand(deleteOrden, conn, transaction);
        cmdOrden.Parameters.AddWithValue("@id", idOrden);
        int filasAfectadas = cmdOrden.ExecuteNonQuery();

        transaction.Commit();

        // ✅ 3. Reordenar los folios del día
        if (filasAfectadas > 0)
        {
            ReordenarFoliosDelDia();
        }

        return filasAfectadas > 0;
    }
    catch (Exception ex)
    {
        transaction.Rollback();
        System.Diagnostics.Debug.WriteLine($"Error al eliminar orden {idOrden}: {ex.Message}");
        return false;
    }
}

    } // cierre clase DatabaseHelper
} // cierre namespace
    



