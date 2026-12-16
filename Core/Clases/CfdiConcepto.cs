using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class CfdiConcepto
    {
        public int IdConcepto { get; set; }
        public int IdCfdi { get; set; }
        public int NumeroConcepto { get; set; }
        public string ClaveProductoServicio { get; set; }
        public string ClaveUnidad { get; set; }
        public string Descripcion { get; set; }
        public decimal Cantidad { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Importe { get; set; }
        public decimal Descuento { get; set; }
        public string ObjetoImpuesto { get; set; }
    }
}
