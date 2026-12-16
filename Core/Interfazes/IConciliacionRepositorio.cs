using Core.Clases;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfazes
{
    public interface IConciliacionRepositorio
    {
        int ImportarEstadoCuenta(EstadoCuenta estadoCuenta,
            IEnumerable<MovimientoBancario> movimientos);
        void ConciliarMovimiento(long idMovimientoBancario,
            int? idcfdi,
            int? idPoliza,
            int idUsuario,
            decimal importe,
            string tipoConciliacion,
            string? observaciones = null);
        IEnumerable<Conciliacion> ListarPorMovimiento(long idMovimientoBancario);
    }
}
