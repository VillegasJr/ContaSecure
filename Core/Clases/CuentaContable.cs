using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class CuentaContable
    {
        public int IdCuenta { get; set; }
        public string CodigoCuenta { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string Naturaleza { get; set; }
        public byte Nivel { get; set; }
        public int? IdCuentaPadre { get; set; }
        public bool PermiteMovimientos { get; set; }
        public bool Activa { get; set; }
    }
}
