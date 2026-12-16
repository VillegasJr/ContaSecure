using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class CfdiImpuesto
    {
        public int IdImpuesto { get; set; }
        public int IdConcepto { get; set; }
        public string TipoImpuesto { get; set; }
        public string Impuesto { get; set; }
        public string TipoFactor { get; set; }
        public decimal? TasaCuota { get; set; }
        public decimal Base { get; set; }
        public decimal? Importe { get; set; }
    }
}
