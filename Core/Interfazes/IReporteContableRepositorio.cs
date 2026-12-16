using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Interfazes
{
    public interface IReporteContableRepositorio
    {
        DataTable ObtenerEstadoPolizas(int? idPeriodo = null);
        DataTable ObtenerBalanzaComprobacion(int idPeriodo);
        DataTable ObtenerCfdiPendientes();
        DataTable ObtenerControlCfdiPagos();
        DataTable ObtenerMovimientosPendientes(int? idCuentaBancaria = null);
        DataTable ObtenerCandidatosConciliacion(long? idMovimientoBancario = null);
        DataTable ObtenerResumenConciliaciones();
        DataTable ObtenerAuditoriaGeneral(string? tablaAfectada = null, int top = 200);
    }
}
