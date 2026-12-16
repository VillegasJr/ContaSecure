using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class Conciliacion
    {
        public long IdConciliacion { get; set; }
        public long IdMovimientoBancario { get; set; }
        public int? IdCfdi { get; set; }
        public int? IdPoliza { get; set; }
        public int IdUsuario { get; set; }
        public decimal ImporteConciliado { get; set; }
        public decimal Diferencia { get; set; }
        public string TipoConciliacion { get; set; }
        public string Estatus { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaConciliacion { get; set; }
    }
}
