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
    public class PeriodoRepositorio : IPeriodoRepositorio
    {
        public int CrearPeriodo(int anio, int mes)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                INSERT INTO periodos_contables (ANIO, MES, ESTADO)
                VALUES (@Anio, @Mes, 'ABIERTO');
                SELECT LAST_INSERT_ID();";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Anio", anio);
            cmd.Parameters.AddWithValue("@Mes", mes);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public PeriodoContable? ObtenerPorId(int idPeriodo)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM periodos_contables WHERE ID_PERIODO = @IdPeriodo LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@IdPeriodo", idPeriodo);

            using MySqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? MapearPeriodo(reader) : null;
        }

        public PeriodoContable? ObtenerPorAnioMes(int anio, int mes)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM periodos_contables WHERE ANIO = @Anio AND MES = @Mes LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@Anio", anio);
            cmd.Parameters.AddWithValue("@Mes", mes);

            using MySqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? MapearPeriodo(reader) : null;
        }

        public IEnumerable<PeriodoContable> ListarTodos()
        {
            List<PeriodoContable> lista = new List<PeriodoContable>();
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM periodos_contables ORDER BY ANIO DESC, MES DESC;", conn);

            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearPeriodo(reader));
            }
            return lista;
        }

        public void CerrarPeriodo(int idPeriodo, int idUsuario)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand("SP_CERRAR_PERIODO", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_periodo", idPeriodo);
            cmd.Parameters.AddWithValue("@p_usuario", idUsuario);
            cmd.ExecuteNonQuery();
        }

        private static PeriodoContable MapearPeriodo(MySqlDataReader r)
        {
            return new PeriodoContable
            {
                IdPeriodo = Convert.ToInt32(r["ID_PERIODO"]),
                Anio = Convert.ToInt32(r["ANIO"]),
                Mes = Convert.ToInt32(r["MES"]),
                Estado = r["ESTADO"].ToString() ?? "ABIERTO",
                CreadoEn = r["CREADO_EN"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CREADO_EN"]),
                CerradoEn = r["CERRADO_EN"] == DBNull.Value ? null : Convert.ToDateTime(r["CERRADO_EN"]),
                IdUsuarioCierra = r["ID_USUARIO_CIERRA"] == DBNull.Value ? null : Convert.ToInt32(r["ID_USUARIO_CIERRA"])
            };
        }
    }
}

