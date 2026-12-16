using Core.Clases;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfazes
{
    public interface IPolizaRepositorio
    {
        int CrearPoliza(Poliza poliza, IEnumerable<DetallePoliza> detalles);
        void AgregarDetalle(DetallePoliza detalle);
        void ActualizarDetalle(DetallePoliza detalle);
        void EliminarDetalle(int idDetalle);
        Poliza? ObtenerPorId(int idPoliza);
        IEnumerable<Poliza> ListarPorPeriodo(int idPeriodo);
        void AplicarPoliza(int idPoliza, int idUsuario);
        void CancelarPoliza(int idPoliza, int idUsuario, string motivo, int? idPolizaReservacion);
    }
}
