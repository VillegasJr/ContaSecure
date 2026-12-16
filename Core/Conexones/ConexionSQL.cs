using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using MySql.Data;

namespace Core.Conexiones
{
    public static class ConexionSQL
    {
        private const string Servidor = "localhost";
        private const string BaseDatos = "control_de_polizas";

        public static MySqlConnection CrearConexion(string rol = "APP")
        {
            string rolNormalizado = (rol ?? "APP").Trim().ToUpperInvariant();

            (string usuario, string password) = rolNormalizado switch
            {
                "APP" => ("usr_app", "AppContable#2026!"),
                "AUDITOR" => ("usr_auditor", "AuditorContable#2026!"),
                "RESPALDO" => ("usr_backup", "BackupContable#2026!"),
                _ => throw new ArgumentException($"Rol de conexión no válido: '{rol}'.", nameof(rol))
            };

            string connectionString =
                $"Server={Servidor};Database={BaseDatos};Uid={usuario};Pwd={password};CharSet=utf8mb4;";

            return new MySqlConnection(connectionString);
        }

        public static bool ProbarConexion(out string mensajeError, string rol = "APP")
        {
            mensajeError = string.Empty;

            try
            {
                using MySqlConnection conexion = CrearConexion(rol);
                conexion.Open();
                return true;
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }
    }
}