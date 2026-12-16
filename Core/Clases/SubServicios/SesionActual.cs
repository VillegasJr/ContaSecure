using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases.SubServicios
{
    public static class SesionActual
    {
        public static Usuario? UsuarioActivo { get; private set; }

        public static bool HaySesionActiva => UsuarioActivo != null;

        public static void IniciarSesion(Usuario usuario)
        {
            UsuarioActivo = usuario ?? throw new ArgumentNullException(nameof(usuario));
        }

        public static void CerrarSesion()
        {
            UsuarioActivo = null;
        }

        public static bool TieneRol(params string[] rolesPermitidos)
        {
            if (UsuarioActivo == null || rolesPermitidos == null || rolesPermitidos.Length == 0)
                return false;

            foreach (string rol in rolesPermitidos)
            {
                if (string.Equals(UsuarioActivo.Rol, rol, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
