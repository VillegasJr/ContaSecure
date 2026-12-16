using Core.Clases;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfazes
{
    public interface IPeriodoRepositorio
    {
        int CrearPeriodo(int anio, int mes);
        PeriodoContable? ObtenerPorId(int idPeriodo);
        PeriodoContable? ObtenerPorAnioMes(int anio, int mes);
        IEnumerable<PeriodoContable> ListarTodos();
        void CerrarPeriodo(int idPeriodo, int idUsuario);
    }
}
