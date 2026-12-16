using Core.Clases;
using Core.Conexiones;
using Core.Interfazes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
    }
}
