using Core.Conexiones;
using Core.Interfazes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Repositorios
{
    public class ReporteContableRepositorio : IReporteContableRepositorio
    {
        public DataTable ObtenerEstadoPolizas(int? idPeriodo = null)
        {
            string sql = "SELECT * FROM vw_estado_polizas";
            if (idPeriodo.HasValue)
            {
                sql = @"
                    SELECT v.*
                    FROM vw_estado_polizas v
                    INNER JOIN polizas p ON p.ID_POLIZA = v.ID_POLIZA
                    WHERE p.ID_PERIODO = @IdPeriodo;";
            }

            return EjecutarConsultaDataTable(sql, "APP", cmd =>
            {
                if (idPeriodo.HasValue)
                    cmd.Parameters.AddWithValue("@IdPeriodo", idPeriodo.Value);
            });
        }

        public DataTable ObtenerBalanzaComprobacion(int idPeriodo)
        {
            string sql = @"
                SELECT * FROM vw_balanza_comprobacion
                WHERE ID_PERIODO = @IdPeriodo
                ORDER BY CODIGO_CUENTA;";

            return EjecutarConsultaDataTable(sql, "APP", cmd =>
            {
                cmd.Parameters.AddWithValue("@IdPeriodo", idPeriodo);
            });
        }

        public DataTable ObtenerCfdiPendientes()
        {
            return EjecutarConsultaDataTable(
                "SELECT * FROM vw_cfdi_pendientes ORDER BY FECHA_EMISION DESC;", "APP");
        }

        public DataTable ObtenerControlCfdiPagos()
        {
            return EjecutarConsultaDataTable(
                "SELECT * FROM vw_control_cfdi_pagos ORDER BY FECHA_EMISION DESC;", "APP");
        }

        public DataTable ObtenerMovimientosPendientes(int? idCuentaBancaria = null)
        {
            string sql = "SELECT * FROM vw_movimientos_pendientes";
            if (idCuentaBancaria.HasValue)
            {
                sql = @"
                    SELECT v.*
                    FROM vw_movimientos_pendientes v
                    INNER JOIN movimientos_bancarios m
                        ON m.ID_MOVIMIENTO_BANCARIO = v.ID_MOVIMIENTO_BANCARIO
                    INNER JOIN estados_cuenta e
                        ON e.ID_ESTADO_CUENTA = m.ID_ESTADO_CUENTA
                    WHERE e.ID_CUENTA_BANCARIA = @IdCuentaBancaria;";
            }

            return EjecutarConsultaDataTable(sql, "APP", cmd =>
            {
                if (idCuentaBancaria.HasValue)
                    cmd.Parameters.AddWithValue("@IdCuentaBancaria", idCuentaBancaria.Value);
            });
        }

        public DataTable ObtenerCandidatosConciliacion(long? idMovimientoBancario = null)
        {
            string sql = "SELECT * FROM vw_candidatos_conciliacion";
            if (idMovimientoBancario.HasValue)
            {
                sql += " WHERE ID_MOVIMIENTO_BANCARIO = @IdMovimiento";
            }
            sql += " ORDER BY DIFERENCIA_DIAS ASC, ID_MOVIMIENTO_BANCARIO DESC;";

            return EjecutarConsultaDataTable(sql, "APP", cmd =>
            {
                if (idMovimientoBancario.HasValue)
                    cmd.Parameters.AddWithValue("@IdMovimiento", idMovimientoBancario.Value);
            });
        }

        public DataTable ObtenerResumenConciliaciones()
        {
            return EjecutarConsultaDataTable(
                "SELECT * FROM vw_resumen_conciliaciones ORDER BY BANCO, NOMBRE_CUENTA;", "APP");
        }

        public DataTable ObtenerAuditoriaGeneral(string? tablaAfectada = null, int top = 200)
        {
            string sql = "SELECT * FROM vw_auditoria_general";
            if (!string.IsNullOrWhiteSpace(tablaAfectada))
            {
                sql += " WHERE TABLA_AFECTADA = @Tabla";
            }
            sql += " ORDER BY FECHA_OPERACION DESC, ID_AUDITORIA DESC LIMIT @Limite;";

            return EjecutarConsultaDataTable(sql, "AUDITOR", cmd =>
            {
                if (!string.IsNullOrWhiteSpace(tablaAfectada))
                    cmd.Parameters.AddWithValue("@Tabla", tablaAfectada.Trim());
                cmd.Parameters.AddWithValue("@Limite", top <= 0 ? 200 : top);
            });
        }

        private static DataTable EjecutarConsultaDataTable(
            string sql,
            string rol,
            Action<MySqlCommand>? configurarParametros = null)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion(rol);
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            configurarParametros?.Invoke(cmd);

            using MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}
