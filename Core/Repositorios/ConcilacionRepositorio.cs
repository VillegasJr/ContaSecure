using Core.Clases;
using Core.Conexiones;
using Core.Interfazes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace Core.Repositorios
{
    public class ConcilacionRepositorio : IConciliacionRepositorio
    {
        public int ImportarEstadoCuenta(EstadoCuenta estadoCuenta, IEnumerable<MovimientoBancario> movimientos)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlTransaction tx = conn.BeginTransaction();
            try
            {
                string sqlEstado = @"
                    INSERT INTO estados_cuenta (
                        ID_CUENTA_BANCARIA, FECHA_INICIO, FECHA_FIN,
                        SALDO_INICIAL, SALDO_FINAL, ARCHIVO_ORIGINAL,
                        HASH_ARCHIVO, ESTATUS
                    )
                    VALUES (
                        @IdCuentaBancaria, @FechaInicio, @FechaFin,
                        @SaldoInicial, @SaldoFinal, @ArchivoOriginal,
                        @HashArchivo, 'IMPORTADO'
                    );
                    SELECT LAST_INSERT_ID();";

                using MySqlCommand cmdEst = new MySqlCommand(sqlEstado, conn, tx);
                cmdEst.Parameters.AddWithValue("@IdCuentaBancaria", estadoCuenta.IdCuentaBancaria);
                cmdEst.Parameters.AddWithValue("@FechaInicio", estadoCuenta.FechaInicio.ToDateTime(TimeOnly.MinValue));
                cmdEst.Parameters.AddWithValue("@FechaFin", estadoCuenta.FechaFin.ToDateTime(TimeOnly.MinValue));
                cmdEst.Parameters.AddWithValue("@SaldoInicial", estadoCuenta.SaldoInicial);
                cmdEst.Parameters.AddWithValue("@SaldoFinal", estadoCuenta.SaldoFinal);
                cmdEst.Parameters.AddWithValue("@ArchivoOriginal", (object?)estadoCuenta.ArchivoOriginal ?? DBNull.Value);
                cmdEst.Parameters.AddWithValue("@HashArchivo", (object?)estadoCuenta.HashArchivo ?? DBNull.Value);

                int idEstadoCuenta = Convert.ToInt32(cmdEst.ExecuteScalar());

                if (movimientos != null)
                {
                    string sqlMov = @"
                        INSERT INTO movimientos_bancarios (
                            ID_ESTADO_CUENTA, FECHA_OPERACION, FECHA_VALOR,
                            REFERENCIA, DESCRIPCION, TIPO_MOVIMIENTO,
                            MONEDA, IMPORTE, SALDO_BANCARIO,
                            HASH_MOVIMIENTO, ESTATUS_CONCILIACION
                        )
                        VALUES (
                            @IdEstadoCuenta, @FechaOperacion, @FechaValor,
                            @Referencia, @Descripcion, @TipoMovimiento,
                            @Moneda, @Importe, @SaldoBancario,
                            @HashMovimiento, 'PENDIENTE'
                        );";

                    foreach (MovimientoBancario mov in movimientos)
                    {
                        using MySqlCommand cmdMov = new MySqlCommand(sqlMov, conn, tx);
                        cmdMov.Parameters.AddWithValue("@IdEstadoCuenta", idEstadoCuenta);
                        cmdMov.Parameters.AddWithValue("@FechaOperacion", mov.FachaOperacion);
                        cmdMov.Parameters.AddWithValue("@FechaValor", mov.FechaValor.HasValue ? mov.FechaValor.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);
                        cmdMov.Parameters.AddWithValue("@Referencia", (object?)mov.Referencia ?? DBNull.Value);
                        cmdMov.Parameters.AddWithValue("@Descripcion", (object?)mov.Descripcion ?? DBNull.Value);
                        cmdMov.Parameters.AddWithValue("@TipoMovimiento", mov.TipoMovimiento);
                        cmdMov.Parameters.AddWithValue("@Moneda", string.IsNullOrWhiteSpace(mov.Moneda) ? "MXN" : mov.Moneda);
                        cmdMov.Parameters.AddWithValue("@Importe", mov.Importe);
                        cmdMov.Parameters.AddWithValue("@SaldoBancario", (object?)mov.SaldoBancario ?? DBNull.Value);
                        cmdMov.Parameters.AddWithValue("@HashMovimiento", mov.HashMovimiento);
                        cmdMov.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return idEstadoCuenta;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void ConciliarMovimiento(
            long idMovimientoBancario,
            int? idCfdi,
            int? idPoliza,
            int idUsuario,
            decimal importe,
            string tipoConciliacion,
            string? observaciones = null)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand("SP_CONCILIAR_MOVIMIENTO", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_movimiento", idMovimientoBancario);
            cmd.Parameters.AddWithValue("@p_cfdi", (object?)idCfdi ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p_poliza", (object?)idPoliza ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p_usuario", idUsuario);
            cmd.Parameters.AddWithValue("@p_importe", importe);
            cmd.Parameters.AddWithValue("@p_tipo", tipoConciliacion);
            cmd.Parameters.AddWithValue("@p_observaciones", (object?)observaciones ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Conciliacion> ListarPorMovimiento(long idMovimientoBancario)
        {
            List<Conciliacion> lista = new List<Conciliacion>();
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT * FROM conciliaciones
                WHERE ID_MOVIMIENTO_BANCARIO = @IdMov
                ORDER BY FECHA_CONCILIACION DESC, ID_CONCILIACION DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdMov", idMovimientoBancario);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Conciliacion
                {
                    IdConciliacion = Convert.ToInt64(r["ID_CONCILIACION"]),
                    IdMovimientoBancario = Convert.ToInt64(r["ID_MOVIMIENTO_BANCARIO"]),
                    IdCfdi = r["ID_CFDI"] == DBNull.Value ? null : Convert.ToInt32(r["ID_CFDI"]),
                    IdPoliza = r["ID_POLIZA"] == DBNull.Value ? null : Convert.ToInt32(r["ID_POLIZA"]),
                    IdUsuario = Convert.ToInt32(r["ID_USUARIO"]),
                    ImporteConciliado = Convert.ToDecimal(r["IMPORTE_CONCILIADO"]),
                    Diferencia = Convert.ToDecimal(r["DIFERENCIA"]),
                    TipoConciliacion = r["TIPO_CONCILIACION"].ToString() ?? "MANUAL",
                    Estatus = r["ESTATUS"].ToString() ?? "PENDIENTE_REVISION",
                    Observaciones = r["OBSERVACIONES"] == DBNull.Value ? null : r["OBSERVACIONES"].ToString(),
                    FechaConciliacion = r["FECHA_CONCILIACION"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["FECHA_CONCILIACION"])
                });
            }

            return lista;
        }
        public IEnumerable<CuentaBancaria> ListarCuentasBancarias(bool soloActivas = true)
        {
            List<CuentaBancaria> lista = new List<CuentaBancaria>();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT ID_CUENTA_BANCARIA, ID_CUENTA_CONTABLE, BANCO, NOMBRE_CUENTA,
                       NUMERO_CUENTA, CLABE, MONEDA, RFC_TITULAR, ACTIVA
                FROM cuentas_bancarias
                WHERE (@SoloActivas = 0 OR ACTIVA = 1)
                ORDER BY BANCO ASC, NOMBRE_CUENTA ASC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SoloActivas", soloActivas ? 1 : 0);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new CuentaBancaria
                {
                    IdCuentaBancaria = Convert.ToInt32(r["ID_CUENTA_BANCARIA"]),
                    IdCuentaContable = Convert.ToInt32(r["ID_CUENTA_CONTABLE"]),
                    Banco = r["BANCO"].ToString() ?? string.Empty,
                    NombreCuenta = r["NOMBRE_CUENTA"].ToString() ?? string.Empty,
                    NumeroCuenta = r["NUMERO_CUENTA"].ToString() ?? string.Empty,
                    Clave = r["CLABE"] == DBNull.Value ? null : r["CLABE"].ToString(),
                    Moneda = r["MONEDA"].ToString() ?? "MXN",
                    RfcTitular = r["RFC_TITULAR"] == DBNull.Value ? null : r["RFC_TITULAR"].ToString(),
                    Activa = Convert.ToBoolean(r["ACTIVA"])
                });
            }

            return lista;
        }

        public IEnumerable<EstadoCuenta> ListarEstadosCuenta(int idCuentaBancaria)
        {
            List<EstadoCuenta> lista = new List<EstadoCuenta>();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT ID_ESTADO_CUENTA, ID_CUENTA_BANCARIA, FECHA_INICIO, FECHA_FIN,
                       SALDO_INICIAL, SALDO_FINAL, ARCHIVO_ORIGINAL, HASH_ARCHIVO,
                       FECHA_IMPORTACION, ESTATUS
                FROM estados_cuenta
                WHERE ID_CUENTA_BANCARIA = @IdCuenta
                ORDER BY FECHA_FIN DESC, ID_ESTADO_CUENTA DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                DateTime fIni = Convert.ToDateTime(r["FECHA_INICIO"]);
                DateTime fFin = Convert.ToDateTime(r["FECHA_FIN"]);

                lista.Add(new EstadoCuenta
                {
                    IdEstadoCuenta = Convert.ToInt32(r["ID_ESTADO_CUENTA"]),
                    IdCuentaBancaria = Convert.ToInt32(r["ID_CUENTA_BANCARIA"]),
                    FechaInicio = DateOnly.FromDateTime(fIni),
                    FechaFin = DateOnly.FromDateTime(fFin),
                    SaldoInicial = Convert.ToDecimal(r["SALDO_INICIAL"]),
                    SaldoFinal = Convert.ToDecimal(r["SALDO_FINAL"]),
                    ArchivoOriginal = r["ARCHIVO_ORIGINAL"] == DBNull.Value ? null : r["ARCHIVO_ORIGINAL"].ToString(),
                    HashArchivo = r["HASH_ARCHIVO"] == DBNull.Value ? null : r["HASH_ARCHIVO"].ToString(),
                    FechaImportacion = r["FECHA_IMPORTACION"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["FECHA_IMPORTACION"]),
                    Estatus = r["ESTATUS"].ToString() ?? "IMPORTADO"
                });
            }

            return lista;
        }

        public IEnumerable<MovimientoBancario> ListarMovimientos(int idCuentaBancaria, int? idEstadoCuenta = null)
        {
            List<MovimientoBancario> lista = new List<MovimientoBancario>();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT m.ID_MOVIMIENTO_BANCARIO, m.ID_ESTADO_CUENTA, m.FECHA_OPERACION,
                       m.FECHA_VALOR, m.REFERENCIA, m.DESCRIPCION, m.TIPO_MOVIMIENTO,
                       m.MONEDA, m.IMPORTE, m.SALDO_BANCARIO, m.HASH_MOVIMIENTO,
                       m.ESTATUS_CONCILIACION
                FROM movimientos_bancarios m
                INNER JOIN estados_cuenta e ON e.ID_ESTADO_CUENTA = m.ID_ESTADO_CUENTA
                WHERE e.ID_CUENTA_BANCARIA = @IdCuenta
                  AND (@IdEstado IS NULL OR m.ID_ESTADO_CUENTA = @IdEstado)
                ORDER BY m.FECHA_OPERACION DESC, m.ID_MOVIMIENTO_BANCARIO DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);
            cmd.Parameters.AddWithValue("@IdEstado", idEstadoCuenta.HasValue ? idEstadoCuenta.Value : DBNull.Value);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                DateTime? fValor = r["FECHA_VALOR"] == DBNull.Value ? null : Convert.ToDateTime(r["FECHA_VALOR"]);

                lista.Add(new MovimientoBancario
                {
                    IdMovimientoBancario = Convert.ToInt64(r["ID_MOVIMIENTO_BANCARIO"]),
                    IdEstadoCuenta = Convert.ToInt32(r["ID_ESTADO_CUENTA"]),
                    FachaOperacion = Convert.ToDateTime(r["FECHA_OPERACION"]),
                    FechaValor = fValor.HasValue ? DateOnly.FromDateTime(fValor.Value) : null,
                    Referencia = r["REFERENCIA"] == DBNull.Value ? null : r["REFERENCIA"].ToString(),
                    Descripcion = r["DESCRIPCION"] == DBNull.Value ? null : r["DESCRIPCION"].ToString(),
                    TipoMovimiento = r["TIPO_MOVIMIENTO"].ToString() ?? string.Empty,
                    Moneda = r["MONEDA"].ToString() ?? "MXN",
                    Importe = Convert.ToDecimal(r["IMPORTE"]),
                    SaldoBancario = r["SALDO_BANCARIO"] == DBNull.Value ? null : Convert.ToDecimal(r["SALDO_BANCARIO"]),
                    HashMovimiento = r["HASH_MOVIMIENTO"].ToString() ?? string.Empty,
                    EstatusConciliacion = r["ESTATUS_CONCILIACION"].ToString() ?? "PENDIENTE"
                });
            }

            return lista;
        }

        public long RegistrarMovimientoManual(int idCuentaBancaria, int? idEstadoCuenta, MovimientoBancario movimiento)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            int idEstadoDestino = idEstadoCuenta ?? 0;

            if (idEstadoDestino <= 0)
            {
                using MySqlCommand cmdBuscar = new MySqlCommand(@"
                    SELECT ID_ESTADO_CUENTA
                    FROM estados_cuenta
                    WHERE ID_CUENTA_BANCARIA = @IdCuenta
                    ORDER BY FECHA_FIN DESC, ID_ESTADO_CUENTA DESC
                    LIMIT 1;", conn);
                cmdBuscar.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);

                object? res = cmdBuscar.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    idEstadoDestino = Convert.ToInt32(res);
                }
                else
                {
                    DateTime fechaBase = movimiento.FachaOperacion.Date;
                    DateTime inicioMes = new DateTime(fechaBase.Year, fechaBase.Month, 1);
                    DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

                    using MySqlCommand cmdCrearEstado = new MySqlCommand(@"
                        INSERT INTO estados_cuenta (
                            ID_CUENTA_BANCARIA, FECHA_INICIO, FECHA_FIN,
                            SALDO_INICIAL, SALDO_FINAL, ARCHIVO_ORIGINAL,
                            HASH_ARCHIVO, ESTATUS
                        )
                        VALUES (
                            @IdCuenta, @FechaInicio, @FechaFin,
                            0.00, @SaldoFinal, 'REGISTRO_MANUAL',
                            @HashArchivo, 'IMPORTADO'
                        );
                        SELECT LAST_INSERT_ID();", conn);

                    cmdCrearEstado.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);
                    cmdCrearEstado.Parameters.AddWithValue("@FechaInicio", inicioMes);
                    cmdCrearEstado.Parameters.AddWithValue("@FechaFin", finMes);
                    cmdCrearEstado.Parameters.AddWithValue("@SaldoFinal", movimiento.SaldoBancario ?? 0.00m);
                    cmdCrearEstado.Parameters.AddWithValue("@HashArchivo", CalcularSha256($"MANUAL|{idCuentaBancaria}|{inicioMes:yyyyMMdd}|{Guid.NewGuid()}"));
                    idEstadoDestino = Convert.ToInt32(cmdCrearEstado.ExecuteScalar());
                }
            }

            string hashMov = string.IsNullOrWhiteSpace(movimiento.HashMovimiento)
                ? CalcularSha256($"{idEstadoDestino}|{movimiento.FachaOperacion:yyyy-MM-dd HH:mm:ss}|{movimiento.TipoMovimiento}|{movimiento.Importe:F2}|{movimiento.Referencia}|{movimiento.Descripcion}|{Guid.NewGuid()}")
                : movimiento.HashMovimiento;

            string sqlInsert = @"
                INSERT INTO movimientos_bancarios (
                    ID_ESTADO_CUENTA, FECHA_OPERACION, FECHA_VALOR,
                    REFERENCIA, DESCRIPCION, TIPO_MOVIMIENTO,
                    MONEDA, IMPORTE, SALDO_BANCARIO,
                    HASH_MOVIMIENTO, ESTATUS_CONCILIACION
                )
                VALUES (
                    @IdEstado, @FechaOperacion, @FechaValor,
                    @Referencia, @Descripcion, @TipoMovimiento,
                    @Moneda, @Importe, @SaldoBancario,
                    @HashMovimiento, 'PENDIENTE'
                );
                SELECT LAST_INSERT_ID();";

            using MySqlCommand cmdMov = new MySqlCommand(sqlInsert, conn);
            cmdMov.Parameters.AddWithValue("@IdEstado", idEstadoDestino);
            cmdMov.Parameters.AddWithValue("@FechaOperacion", movimiento.FachaOperacion);
            cmdMov.Parameters.AddWithValue("@FechaValor", movimiento.FechaValor.HasValue ? movimiento.FechaValor.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);
            cmdMov.Parameters.AddWithValue("@Referencia", string.IsNullOrWhiteSpace(movimiento.Referencia) ? DBNull.Value : movimiento.Referencia.Trim());
            cmdMov.Parameters.AddWithValue("@Descripcion", string.IsNullOrWhiteSpace(movimiento.Descripcion) ? DBNull.Value : movimiento.Descripcion.Trim());
            cmdMov.Parameters.AddWithValue("@TipoMovimiento", movimiento.TipoMovimiento);
            cmdMov.Parameters.AddWithValue("@Moneda", string.IsNullOrWhiteSpace(movimiento.Moneda) ? "MXN" : movimiento.Moneda);
            cmdMov.Parameters.AddWithValue("@Importe", movimiento.Importe);
            cmdMov.Parameters.AddWithValue("@SaldoBancario", movimiento.SaldoBancario.HasValue ? movimiento.SaldoBancario.Value : DBNull.Value);
            cmdMov.Parameters.AddWithValue("@HashMovimiento", hashMov);

            return Convert.ToInt64(cmdMov.ExecuteScalar());
        }

        private static string CalcularSha256(string texto)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
        public DataTable ListarMovimientosParaConciliar(int idCuentaBancaria, string filtroEstatus)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT m.ID_MOVIMIENTO_BANCARIO,
                       m.FECHA_OPERACION,
                       m.TIPO_MOVIMIENTO,
                       m.REFERENCIA,
                       m.DESCRIPCION,
                       m.MONEDA,
                       m.IMPORTE,
                       m.SALDO_BANCARIO,
                       m.ESTATUS_CONCILIACION
                FROM movimientos_bancarios m
                INNER JOIN estados_cuenta e ON e.ID_ESTADO_CUENTA = m.ID_ESTADO_CUENTA
                WHERE e.ID_CUENTA_BANCARIA = @IdCuenta
                  AND (
                        @Filtro = 'TODOS'
                        OR (@Filtro = 'PENDIENTES_ACTIVOS' AND m.ESTATUS_CONCILIACION IN ('PENDIENTE', 'PARCIAL', 'REVISAR'))
                        OR (m.ESTATUS_CONCILIACION = @Filtro)
                      )
                ORDER BY m.FECHA_OPERACION DESC, m.ID_MOVIMIENTO_BANCARIO DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);
            cmd.Parameters.AddWithValue("@Filtro", string.IsNullOrWhiteSpace(filtroEstatus) ? "PENDIENTES_ACTIVOS" : filtroEstatus);

            using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ListarCandidatosConciliacion(long idMovimientoBancario)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT ID_CFDI,
                       UUID,
                       RFC_EMISOR,
                       RFC_RECEPTOR,
                       TIPO_COMPROBANTE,
                       TOTAL_MONEDA,
                       MONEDA_CFDI,
                       DIFERENCIA_DIAS
                FROM vw_candidatos_conciliacion
                WHERE ID_MOVIMIENTO_BANCARIO = @IdMov
                ORDER BY DIFERENCIA_DIAS ASC, ID_CFDI DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdMov", idMovimientoBancario);

            using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ListarConciliacionesPorCuenta(int idCuentaBancaria)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT c.ID_CONCILIACION,
                       c.ID_MOVIMIENTO_BANCARIO,
                       m.FECHA_OPERACION,
                       m.REFERENCIA,
                       c.ID_CFDI,
                       cf.UUID,
                       c.ID_POLIZA,
                       p.NUMERO_POLIZA,
                       c.IMPORTE_CONCILIADO,
                       c.DIFERENCIA,
                       c.TIPO_CONCILIACION,
                       c.ESTATUS,
                       c.OBSERVACIONES,
                       c.FECHA_CONCILIACION
                FROM conciliaciones c
                INNER JOIN movimientos_bancarios m ON m.ID_MOVIMIENTO_BANCARIO = c.ID_MOVIMIENTO_BANCARIO
                INNER JOIN estados_cuenta e ON e.ID_ESTADO_CUENTA = m.ID_ESTADO_CUENTA
                LEFT JOIN comprobantes_fiscales cf ON cf.ID_CFDI = c.ID_CFDI
                LEFT JOIN polizas p ON p.ID_POLIZA = c.ID_POLIZA
                WHERE e.ID_CUENTA_BANCARIA = @IdCuenta
                ORDER BY c.FECHA_CONCILIACION DESC, c.ID_CONCILIACION DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);

            using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ListarPolizasDisponibles()
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT ID_POLIZA,
                       CONCAT(NUMERO_POLIZA, ' - ', TIPO_POLIZA, ' (', DATE_FORMAT(FECHA, '%Y-%m-%d'), ')') AS DESCRIPCION_POLIZA
                FROM polizas
                WHERE ESTATUS IN ('BORRADOR', 'APLICADA')
                ORDER BY FECHA DESC, ID_POLIZA DESC
                LIMIT 200;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DataRow filaVacia = dt.NewRow();
            filaVacia["ID_POLIZA"] = DBNull.Value;
            filaVacia["DESCRIPCION_POLIZA"] = "(Sin póliza)";
            dt.Rows.InsertAt(filaVacia, 0);

            return dt;
        }

        public DataTable ObtenerResumenConciliacion(int idCuentaBancaria)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT COALESCE(MOVIMIENTOS_CONCILIADOS, 0) AS CONCILIADOS,
                       COALESCE(MOVIMIENTOS_PENDIENTES, 0) + COALESCE(MOVIMIENTOS_PARCIALES, 0) AS PENDIENTES,
                       COALESCE(IMPORTE_CONCILIADO, 0.00) AS IMP_CONCILIADO,
                       COALESCE(IMPORTE_PENDIENTE, 0.00) AS IMP_PENDIENTE
                FROM vw_resumen_conciliaciones
                WHERE ID_CUENTA_BANCARIA = @IdCuenta;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);

            using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public int EjecutarConciliacionAutomatica(int idCuentaBancaria, int idUsuario, int maxDiasDiferencia = 3)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sqlCandidatos = @"
                SELECT c.ID_MOVIMIENTO_BANCARIO,
                       c.ID_CFDI,
                       c.TOTAL_MONEDA
                FROM vw_candidatos_conciliacion c
                INNER JOIN movimientos_bancarios m ON m.ID_MOVIMIENTO_BANCARIO = c.ID_MOVIMIENTO_BANCARIO
                INNER JOIN estados_cuenta e ON e.ID_ESTADO_CUENTA = m.ID_ESTADO_CUENTA
                WHERE e.ID_CUENTA_BANCARIA = @IdCuenta
                  AND c.DIFERENCIA_DIAS <= @MaxDias
                ORDER BY c.DIFERENCIA_DIAS ASC;";

            var parejas = new List<(long IdMov, int IdCfdi, decimal Importe)>();
            using (MySqlCommand cmd = new MySqlCommand(sqlCandidatos, conn))
            {
                cmd.Parameters.AddWithValue("@IdCuenta", idCuentaBancaria);
                cmd.Parameters.AddWithValue("@MaxDias", maxDiasDiferencia);

                using MySqlDataReader r = cmd.ExecuteReader();
                var movimientosYaTomados = new HashSet<long>();
                while (r.Read())
                {
                    long idMov = Convert.ToInt64(r["ID_MOVIMIENTO_BANCARIO"]);
                    if (movimientosYaTomados.Contains(idMov)) continue;

                    int idCfdi = Convert.ToInt32(r["ID_CFDI"]);
                    decimal imp = Convert.ToDecimal(r["TOTAL_MONEDA"]);
                    movimientosYaTomados.Add(idMov);
                    parejas.Add((idMov, idCfdi, imp));
                }
            }

            int conciliados = 0;
            foreach (var p in parejas)
            {
                ConciliarMovimiento(
                    p.IdMov,
                    p.IdCfdi,
                    null,
                    idUsuario,
                    p.Importe,
                    "AUTOMATICA",
                    "Conciliación automática por coincidencia de importe, moneda y fecha");
                conciliados++;
            }

            return conciliados;
        }

        public void CancelarConciliacion(long idConciliacion)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(@"
                UPDATE conciliaciones
                SET ESTATUS = 'CANCELADA'
                WHERE ID_CONCILIACION = @IdConciliacion;", conn);
            cmd.Parameters.AddWithValue("@IdConciliacion", idConciliacion);
            cmd.ExecuteNonQuery();
        }
    }
}
