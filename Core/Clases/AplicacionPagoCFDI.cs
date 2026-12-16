using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class AplicacionPagoCFDI
    {
        public int IdAplicacion { get; set; }
        public int IdCfdiPago { get; set; }
        public int IdCfdiDocumento { get; set; }
        public int NumeroParcialidad { get; set; }
        public decimal SalarioAnteriorMoneda { get; set; }
        public decimal MontoPagadoMoneda { get; set; }
        public decimal SaldoInsolutoMoneda { get; set; }
        public decimal TipoCambioPago { get; set; }
        public decimal MontoPagadoMxn { get; set; }
        public decimal DiferenciaCambiariaMxn { get; set; }
        public DateTime FechaPago { get; set; }
    }
}
