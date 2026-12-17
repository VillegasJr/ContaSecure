using Core.Clases;
using System;
using System.Collections.Generic;
using System.Data;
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
        IEnumerable<CuentaBancaria> ListarCuentasBancarias(bool soloActivas = true);
        IEnumerable<EstadoCuenta> ListarEstadosCuenta(int idCuentaBancaria);
        IEnumerable<MovimientoBancario> ListarMovimientos(int idCuentaBancaria, int? idEstadoCuenta = null);
        long RegistrarMovimientoManual(int idCuentaBancaria, int? idEstadoCuenta, MovimientoBancario movimiento);
        DataTable ListarMovimientosParaConciliar(int idCuentaBancaria, string filtroEstatus);
        DataTable ListarCandidatosConciliacion(long idMovimientoBancario);
        DataTable ListarConciliacionesPorCuenta(int idCuentaBancaria);
        DataTable ListarPolizasDisponibles();
        DataTable ObtenerResumenConciliacion(int idCuentaBancaria);
        int EjecutarConciliacionAutomatica(int idCuentaBancaria, int idUsuario, int maxDiasDiferencia = 3);
        void CancelarConciliacion(long idConciliacion);
    }
}
