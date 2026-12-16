using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class CuentaBancaria
    {
        public int IdCuentaBancaria { get; set; }
        public int IdCuentaContable { get; set; }
        public string Banco { get; set; }
        public string NombreCuenta { get; set; }
        public string NumeroCuenta { get; set; }
        public string? Clave { get; set; }
        public string Moneda { get; set; }
        public string? RfcTitular { get; set; }
        public bool Activa { get; set; }
    }
}
