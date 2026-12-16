using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class MovimientoBancario
    {
        public long IdMovimientoBancario { get; set; }
        public int IdEstadoCuenta { get; set; }
        public DateTime FachaOperacion { get; set; }
        public DateOnly? FechaValor { get; set; }
        public string? Referencia { get; set; }
        public string? Descripcion { get; set; }
        public string TipoMovimiento { get; set; }
        public string Moneda { get; set; }
        public decimal Importe { get; set; }
        public decimal? SaldoBancario { get; set; }
        public string HashMovimiento { get; set; }
        public string EstatusConciliacion { get; set; }
    }
}
