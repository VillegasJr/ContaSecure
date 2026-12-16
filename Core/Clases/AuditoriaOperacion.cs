using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class AuditoriaOperacion
    {
        public long IdAuditoria { get; set; }
        public int? IdUsuario { get; set; }
        public string TablaAfectada { get; set; }
        public string IdRegistro { get; set; }
        public string Operacion { get; set; }
        public string? Descripcion { get; set; }
        public string? DatosAnteriores { get; set; }
        public string? DatosNuevos { get; set; }
        public DateTime FechaOperacion { get; set; }
    }
}
