using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases
{
    public class ComprobanteFiscal
    {
        public int IdCfdi { get; set; }
        public int? IdUsuario { get; set; }
        public string Uuid { get; set; }
        public string VersionCfdi { get; set; }
        public string RfcEmisor { get; set; }
        public string? NombreEmisor { get; set; }
        public string RfcReceptor { get; set; }
        public string? NombreReceptor { get; set; }
        public string? RegimenFiscalEmisor { get; set; }
        public string? RegimenFiscalReceptor { get; set; }
        public string? DomicilioFiscalReceptor { get; set; }
        public string? UsoCfdi { get; set; }
        public string? LugarExpedicion { get; set; }
        public string? Exportacion { get; set; }
        public string TipoComprobante { get; set; }
        public string? MetodoPago { get; set; }
        public string? FormaPago { get; set; }
        public string Moneda { get; set; }
        public decimal TipoCambio { get; set; }
        public decimal SubtotalMoneda { get; set; }
        public decimal DescuentoMoneda { get; set; }
        public decimal IvaMoneda { get; set; }
        public decimal RetencionesMoneda { get; set; }
        public decimal TotalMoneda { get; set; }
        public decimal SubtotalMxn { get; set; }
        public decimal IvaMxn { get; set; }
        public decimal TotalMxn { get; set; }
        public decimal SaldoPendienteMoneda { get; set; }
        public string EstatusCfdi { get; set; }
        public string EstatusSat { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaCertificacion { get; set; }
        public DateTime? FechaValidacionSat { get; set; }
        public string? RfcProveedorCertificacion { get; set; }
        public string? XmlNombre { get; set; }
        public string? XmlSha256 { get; set; }
        public byte[]? XmlArchivo { get; set; }
        public string? Observaciones { get; set; }

    }
}
