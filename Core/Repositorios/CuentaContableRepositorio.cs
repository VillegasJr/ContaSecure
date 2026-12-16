using Core.Clases;
using Core.Conexiones;
using Core.Interfazes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositorios
{
    public class CuentaContableRepositorio : ICuentaContableRepositorio
    {
        private const string BaseSelect = @"
            SELECT
                ID_CUENTA,
                CODIGO_CUENTA,
                NOMBRE,
                TIPO,
                NATURALEZA,
                NIVEL,
                ID_CUENTA_PADRE,
                PERMITE_MOVIMIENTOS,
                ACTIVA
            FROM catalogo_cuentas";

        public IEnumerable<CuentaContable> ListarTodas(bool soloActivas = true)
        {
            var lista = new List<CuentaContable>();
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = BaseSelect;
            if (soloActivas)
                sql += " WHERE ACTIVA = 1";
            sql += " ORDER BY CODIGO_CUENTA;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                lista.Add(MapearCuenta(reader));

            return lista;
        }

        public IEnumerable<CuentaContable> ListarQuePermitenMovimientos(bool soloActivas = true)
        {
            var lista = new List<CuentaContable>();
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = BaseSelect + " WHERE PERMITE_MOVIMIENTOS = 1";
            if (soloActivas)
                sql += " AND ACTIVA = 1";
            sql += " ORDER BY CODIGO_CUENTA;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                lista.Add(MapearCuenta(reader));

            return lista;
        }

        public IEnumerable<CuentaContable> ListarPorTipo(string tipo, bool soloActivas = true)
        {
            var lista = new List<CuentaContable>();
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = BaseSelect + " WHERE TIPO = @Tipo";
            if (soloActivas)
                sql += " AND ACTIVA = 1";
            sql += " ORDER BY CODIGO_CUENTA;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Tipo", tipo);

            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapearCuenta(reader));

            return lista;
        }

        public CuentaContable? ObtenerPorId(int idCuenta)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = BaseSelect + " WHERE ID_CUENTA = @IdCuenta LIMIT 1;";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCuenta", idCuenta);

            using MySqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? MapearCuenta(reader) : null;
        }

        public CuentaContable? ObtenerPorCodigo(string codigoCuenta)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = BaseSelect + " WHERE CODIGO_CUENTA = @CodigoCuenta LIMIT 1;";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CodigoCuenta", codigoCuenta);

            using MySqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? MapearCuenta(reader) : null;
        }

        private static CuentaContable MapearCuenta(MySqlDataReader r)
        {
            return new CuentaContable
            {
                IdCuenta = Convert.ToInt32(r["ID_CUENTA"]),
                CodigoCuenta = r["CODIGO_CUENTA"].ToString() ?? string.Empty,
                Nombre = r["NOMBRE"].ToString() ?? string.Empty,
                Tipo = r["TIPO"].ToString() ?? string.Empty,
                Naturaleza = r["NATURALEZA"].ToString() ?? string.Empty,
                Nivel = Convert.ToByte(r["NIVEL"]),
                IdCuentaPadre = r["ID_CUENTA_PADRE"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(r["ID_CUENTA_PADRE"]),
                PermiteMovimientos = Convert.ToBoolean(r["PERMITE_MOVIMIENTOS"]),
                Activa = Convert.ToBoolean(r["ACTIVA"])
            };
        }
    }
}
