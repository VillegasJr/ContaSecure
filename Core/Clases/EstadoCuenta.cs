using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class EstadoCuenta
    {
        public int IdEstadoCuenta { get; set; }
        public int IdCuentaBancaria { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal SaldoFinal { get; set; }
        public string? ArchivoOriginal { get; set; }
        public string? HashArchivo { get; set; }
        public DateTime FechaImportacion { get; set; }
        public string Estatus { get; set; }
    }
}
