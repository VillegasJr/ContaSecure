using Core.Clases;
using Core.Conexiones;
using Core.Interfazes;
using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Repositorios
{
    public class PolizaRepositorio : IPolizaRepositorio
    {
        public int CrearPoliza(Poliza poliza, IEnumerable<DetallePoliza> detalles)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlTransaction tx = conn.BeginTransaction();
            try
            {
                string sqlPoliza = @"
                    INSERT INTO polizas (
                        NUMERO_POLIZA, ID_PERIODO, ID_USUARIO, FECHA,
                        TIPO_POLIZA, CONCEPTO, ESTATUS
                    )
                    VALUES (
                        @NumeroPoliza, @IdPeriodo, @IdUsuario, @Fecha,
                        @TipoPoliza, @Concepto, 'BORRADOR'
                    );
                    SELECT LAST_INSERT_ID();";

                using MySqlCommand cmdPoliza = new MySqlCommand(sqlPoliza, conn, tx);
                cmdPoliza.Parameters.AddWithValue("@NumeroPoliza", poliza.NumeroPoliza);
                cmdPoliza.Parameters.AddWithValue("@IdPeriodo", poliza.IdPeriodo);
                cmdPoliza.Parameters.AddWithValue("@IdUsuario", poliza.IdUsuario);
                cmdPoliza.Parameters.AddWithValue("@Fecha", poliza.Fecha.ToDateTime(TimeOnly.MinValue));
                cmdPoliza.Parameters.AddWithValue("@TipoPoliza", poliza.TipoPoliza);
                cmdPoliza.Parameters.AddWithValue("@Concepto", poliza.Concepto);

                int idPoliza = Convert.ToInt32(cmdPoliza.ExecuteScalar());

                if (detalles != null)
                {
                    foreach (DetallePoliza det in detalles)
                    {
                        InsertarDetalleEnTransaccion(conn, tx, idPoliza, det);
                    }
                }

                tx.Commit();
                return idPoliza;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void AgregarDetalle(DetallePoliza detalle)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();
            InsertarDetalleEnTransaccion(conn, null, detalle.IdPoliza, detalle);
        }

        private static void InsertarDetalleEnTransaccion(MySqlConnection conn, MySqlTransaction? tx, int idPoliza, DetallePoliza det)
        {
            string sqlDetalle = @"
                INSERT INTO detalle_poliza (
                    ID_POLIZA, ID_CUENTA, ID_CFDI, MONEDA, TIPO_CAMBIO,
                    CARGO_MONEDA, ABONO_MONEDA, CARGO, ABONO, REFERENCIA, CONCEPTO
                )
                VALUES (
                    @IdPoliza, @IdCuenta, @IdCfdi, @Moneda, @TipoCambio,
                    @CargoMoneda, @AbonoMoneda, @Cargo, @Abono, @Referencia, @Concepto
                );";

            using MySqlCommand cmd = new MySqlCommand(sqlDetalle, conn, tx);
            cmd.Parameters.AddWithValue("@IdPoliza", idPoliza);
            cmd.Parameters.AddWithValue("@IdCuenta", det.IdCuenta);
            cmd.Parameters.AddWithValue("@IdCfdi", (object?)det.IdCFDI ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Moneda", string.IsNullOrWhiteSpace(det.Moneda) ? "MXN" : det.Moneda);
            cmd.Parameters.AddWithValue("@TipoCambio", det.TipoCambio <= 0 ? 1.000000m : det.TipoCambio);
            cmd.Parameters.AddWithValue("@CargoMoneda", det.CargoMoneda);
            cmd.Parameters.AddWithValue("@AbonoMoneda", det.AbonoMoneda);
            cmd.Parameters.AddWithValue("@Cargo", det.Cargo);
            cmd.Parameters.AddWithValue("@Abono", det.Abono);
            cmd.Parameters.AddWithValue("@Referencia", (object?)det.Referencia ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Concepto", (object?)det.Concepto ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void ActualizarDetalle(DetallePoliza detalle)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                UPDATE detalle_poliza
                SET ID_CUENTA = @IdCuenta,
                    ID_CFDI = @IdCfdi,
                    MONEDA = @Moneda,
                    TIPO_CAMBIO = @TipoCambio,
                    CARGO_MONEDA = @CargoMoneda,
                    ABONO_MONEDA = @AbonoMoneda,
                    CARGO = @Cargo,
                    ABONO = @Abono,
                    REFERENCIA = @Referencia,
                    CONCEPTO = @Concepto
                WHERE ID_DETALLE = @IdDetalle;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdDetalle", detalle.IdDetalle);
            cmd.Parameters.AddWithValue("@IdCuenta", detalle.IdCuenta);
            cmd.Parameters.AddWithValue("@IdCfdi", (object?)detalle.IdCFDI ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Moneda", detalle.Moneda);
            cmd.Parameters.AddWithValue("@TipoCambio", detalle.TipoCambio);
            cmd.Parameters.AddWithValue("@CargoMoneda", detalle.CargoMoneda);
            cmd.Parameters.AddWithValue("@AbonoMoneda", detalle.AbonoMoneda);
            cmd.Parameters.AddWithValue("@Cargo", detalle.Cargo);
            cmd.Parameters.AddWithValue("@Abono", detalle.Abono);
            cmd.Parameters.AddWithValue("@Referencia", (object?)detalle.Referencia ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Concepto", (object?)detalle.Concepto ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void EliminarDetalle(int idDetalle)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM detalle_poliza WHERE ID_DETALLE = @IdDetalle;", conn);
            cmd.Parameters.AddWithValue("@IdDetalle", idDetalle);
            cmd.ExecuteNonQuery();
        }

        public Poliza? ObtenerPorId(int idPoliza)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM polizas WHERE ID_POLIZA = @IdPoliza LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@IdPoliza", idPoliza);

            using MySqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapearPoliza(reader);
        }

        public IEnumerable<Poliza> ListarPorPeriodo(int idPeriodo)
        {
            List<Poliza> lista = new List<Poliza>();
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM polizas WHERE ID_PERIODO = @IdPeriodo ORDER BY ID_POLIZA DESC;", conn);
            cmd.Parameters.AddWithValue("@IdPeriodo", idPeriodo);

            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearPoliza(reader));
            }
            return lista;
        }

        public void AplicarPoliza(int idPoliza, int idUsuario)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand("SP_APLICAR_POLIZA", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_id_poliza", idPoliza);
            cmd.Parameters.AddWithValue("@p_id_usuario", idUsuario);
            cmd.ExecuteNonQuery();
        }

        public void CancelarPoliza(int idPoliza, int idUsuario, string motivo, int? idPolizaReversion)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand("SP_CANCELAR_POLIZA", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_id_poliza", idPoliza);
            cmd.Parameters.AddWithValue("@p_usuario", idUsuario);
            cmd.Parameters.AddWithValue("@p_motivo", motivo);
            cmd.Parameters.AddWithValue("@p_reversion", (object?)idPolizaReversion ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        private static Poliza MapearPoliza(MySqlDataReader r)
        {
            return new Poliza
            {
                IdPoliza = Convert.ToInt32(r["ID_POLIZA"]),
                NumeroPoliza = r["NUMERO_POLIZA"].ToString() ?? string.Empty,
                IdPeriodo = Convert.ToInt32(r["ID_PERIODO"]),
                IdUsuario = Convert.ToInt32(r["ID_USUARIO"]),
                IdUsuarioAplica = r["ID_USUARIO_APLICA"] == DBNull.Value ? null : Convert.ToInt32(r["ID_USUARIO_APLICA"]),
                IdUsuarioCancela = r["ID_USUARIO_CANCELA"] == DBNull.Value ? null : Convert.ToInt32(r["ID_USUARIO_CANCELA"]),
                IdPolizaReversion = r["ID_POLIZA_REVERSION"] == DBNull.Value ? null : Convert.ToInt32(r["ID_POLIZA_REVERSION"]),
                Fecha = DateOnly.FromDateTime(Convert.ToDateTime(r["FECHA"])),
                TipoPoliza = r["TIPO_POLIZA"].ToString() ?? string.Empty,
                Concepto = r["CONCEPTO"].ToString() ?? string.Empty,
                Estatus = r["ESTATUS"].ToString() ?? "BORRADOR",
                MotivoCancelacion = r["MOTIVO_CANCELACION"] == DBNull.Value ? null : r["MOTIVO_CANCELACION"].ToString(),
                CreadaEn = r["CREADA_EN"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CREADA_EN"]),
                AplicadaEn = r["APLICADA_EN"] == DBNull.Value ? null : Convert.ToDateTime(r["APLICADA_EN"]),
                CanceladaEn = r["CANCELADA_EN"] == DBNull.Value ? null : Convert.ToDateTime(r["CANCELADA_EN"]),
                FechaUltimaModificacion = r["FECHA_ULTIMA_MODIFICACION"] == DBNull.Value ? null : Convert.ToDateTime(r["FECHA_ULTIMA_MODIFICACION"])
            };
        }
    }
}
