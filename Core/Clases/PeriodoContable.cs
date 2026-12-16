using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class PeriodoContable
    {
        public int IdPeriodo { get; set; }
        public int Anio { get; set; }
        public int Mes { get; set; }
        public string Estado { get; set; }
        public DateTime CreadoEn { get; set; }
        public DateTime? CerradoEn { get; set; }
        public int? IdUsuarioCierra { get; set; }
    }
}
