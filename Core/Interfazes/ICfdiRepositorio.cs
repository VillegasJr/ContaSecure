using Core.Clases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Interfazes
{
    public interface ICfdiRepositorio
    {
        int RegistrarComprobante(ComprobanteFiscal comprobante,
            IEnumerable<CfdiConcepto>? conceptos = null,
            IEnumerable<CfdiImpuesto>? impuestos = null,
            IEnumerable<RelacionCfdi>? relaciones = null);
        ComprobanteFiscal? ObtenerPorId(int idCfdi);
        ComprobanteFiscal? ObtenerPorUuid(string uuid);
        void RegistrarPagoCfdi(int idPago,
            int idDocumento,
            int parcialidad,
            decimal monto,
            decimal tipoCambio,
            decimal montoMxn,
            decimal diferenciaCambiariaMxn,
            DateTime? fechaPago = null);
        void ActualizarEstatusSat(int idCfdi,
            string estatusSat,
            int idUsuario);
        IEnumerable<ComprobanteFiscal> ListarComprobantes(
            string? busqueda = null,
            string? tipoComprobante = null,
            string? estatusCfdi = null,
            string? estatusSat = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null);

        IEnumerable<CfdiConcepto> ObtenerConceptosPorCfdi(int idCfdi);

        IEnumerable<CfdiImpuesto> ObtenerImpuestosPorCfdi(int idCfdi);

        void CancelarComprobante(int idCfdi, int idUsuario, string? motivo = null);
        IEnumerable<AplicacionPagoCFDI> ObtenerAplicacionesPago(int? idCfdiDocumento = null);
        DataTable ListarControlCfdiPagos(string? busqueda = null);
    }
}
