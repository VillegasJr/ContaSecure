using Core.Clases;
using Core.Conexiones;
using Core.Interfazes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Core.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        public static string HashearPassword(string passwordPlano)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(passwordPlano));
            return Convert.ToHexString(bytes);
        }

        public Usuario? Autenticar(string correo, string passwordPlano)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(passwordPlano))
                return null;

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"SELECT ID_USUARIO, NOMBRE, CORREO, PASSWORD_HASH, ROL, ACTIVO, CREADO_EN
                FROM usuarios
                WHERE LOWER(CORREO) = LOWER(@Correo)
                  AND ACTIVO = TRUE
                LIMIT 1;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Correo", correo.Trim());

            using MySqlDataReader r = cmd.ExecuteReader();
            if (!r.Read())
                return null;

            string hashGuardado = r["PASSWORD_HASH"]?.ToString() ?? string.Empty;
            string hashIngresado = HashearPassword(passwordPlano);

            if (!string.Equals(hashGuardado, hashIngresado, StringComparison.OrdinalIgnoreCase))
                return null;

            return MapearUsuario(r);
        }

        public Usuario? ObtenerPorId(int idUsuario)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"SELECT ID_USUARIO, NOMBRE, CORREO, PASSWORD_HASH, ROL, ACTIVO, CREADO_EN
                FROM usuarios
                WHERE ID_USUARIO = @IdUsuario
                LIMIT 1;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

            using MySqlDataReader r = cmd.ExecuteReader();
            return r.Read() ? MapearUsuario(r) : null;
        }

        public IEnumerable<Usuario> ListarTodos()
        {
            List<Usuario> lista = new List<Usuario>();
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"SELECT ID_USUARIO, NOMBRE, CORREO, PASSWORD_HASH, ROL, ACTIVO, CREADO_EN
                FROM usuarios
                ORDER BY NOMBRE ASC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(MapearUsuario(r));
            }

            return lista;
        }

        public int CrearUsuario(Usuario usuario, string passwordPlano)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"INSERT INTO usuarios (NOMBRE, CORREO, PASSWORD_HASH, ROL, ACTIVO)
                VALUES (@Nombre, @Correo, @PasswordHash, @Rol, @Activo);
                SELECT LAST_INSERT_ID();";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre.Trim());
            cmd.Parameters.AddWithValue("@Correo", usuario.Correo.Trim());
            cmd.Parameters.AddWithValue("@PasswordHash", HashearPassword(passwordPlano));
            cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static Usuario MapearUsuario(MySqlDataReader r)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(r["ID_USUARIO"]),
                Nombre = r["NOMBRE"]?.ToString() ?? string.Empty,
                Correo = r["CORREO"]?.ToString() ?? string.Empty,
                PasswordHash = r["PASSWORD_HASH"]?.ToString() ?? string.Empty,
                Rol = r["ROL"]?.ToString() ?? "AUXILIAR",
                Activo = Convert.ToBoolean(r["ACTIVO"]),
                CreadoEn = r["CREADO_EN"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CREADO_EN"])
            };
        }
    }
}
