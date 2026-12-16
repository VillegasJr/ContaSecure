using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class DetallePoliza
    {
        public int IdDetalle { get; set; }
        public int IdPoliza { get; set; }
        public int IdCuenta { get; set; }
        public int? IdCFDI { get; set; }
        public string Moneda { get; set; }
        public decimal TipoCambio { get; set; }
        public decimal CargoMoneda { get; set; }
        public decimal AbonoMoneda { get; set; }
        public decimal Cargo { get; set; }
        public decimal Abono { get; set; }
        public string Referencia { get; set; }
        public string Concepto { get; set; }
    }
}
