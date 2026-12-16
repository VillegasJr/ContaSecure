using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class Poliza
    {
        public int IdPoliza { get; set; }
        public string NumeroPoliza { get; set; }
        public int IdPeriodo { get; set; }
        public int IdUsuario { get; set; }
        public int? IdUsuarioAplica { get; set; }
        public int? IdUsuarioCancela { get; set; }
        public int? IdPolizaReversion { get; set; }
        public DateOnly Fecha{ get; set; }
        public string TipoPoliza { get; set; }
        public string Concepto { get; set; }
        public string Estatus { get; set; }
        public string MotivoCancelacion { get; set; }
        public DateTime CreadaEn { get; set; }
        public DateTime? AplicadaEn { get; set; }
        public DateTime? CanceladaEn { get; set; }
        public DateTime? FechaUltimaModificacion { get; set; }
    }
}
