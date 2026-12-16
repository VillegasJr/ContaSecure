using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class RelacionCfdi
    {
        public int IdRelacion { get; set; }
        public int IdCfdiOrigen { get; set; }
        public int IdCfdiRelacionado { get; set; }
        public string TipoRelacion { get; set; }
    }
}
