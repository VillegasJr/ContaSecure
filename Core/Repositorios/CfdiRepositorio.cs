using Core.Clases;
using Core.Conexiones;
using Core.Interfazes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Repositorios
{
    public class CfdiRepositorio : ICfdiRepositorio
    {
        public int RegistrarComprobante(
            ComprobanteFiscal comprobante,
            IEnumerable<CfdiConcepto>? conceptos = null,
            IEnumerable<CfdiImpuesto>? impuestos = null,
            IEnumerable<RelacionCfdi>? relaciones = null)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlTransaction tx = conn.BeginTransaction();
            try
            {
                string sqlCfdi = @"
                    INSERT INTO comprobantes_fiscales (
                        ID_USUARIO, UUID, VERSION_CFDI, RFC_EMISOR, NOMBRE_EMISOR,
                        RFC_RECEPTOR, NOMBRE_RECEPTOR, REGIMEN_FISCAL_EMISOR,
                        REGIMEN_FISCAL_RECEPTOR, DOMICILIO_FISCAL_RECEPTOR,
                        USO_CFDI, LUGAR_EXPEDICION, EXPORTACION, TIPO_COMPROBANTE,
                        METODO_PAGO, FORMA_PAGO, MONEDA, TIPO_CAMBIO,
                        SUBTOTAL_MONEDA, DESCUENTO_MONEDA, IVA_MONEDA,
                        RETENCIONES_MONEDA, TOTAL_MONEDA, SUBTOTAL_MXN,
                        IVA_MXN, TOTAL_MXN, SALDO_PENDIENTE_MONEDA,
                        ESTATUS_CFDI, ESTATUS_SAT, FECHA_EMISION,
                        FECHA_CERTIFICACION, FECHA_VALIDACION_SAT,
                        RFC_PROVEEDOR_CERTIFICACION, XML_NOMBRE, XML_SHA256,
                        XML_ARCHIVO, OBSERVACIONES
                    )
                    VALUES (
                        @IdUsuario, @Uuid, @VersionCfdi, @RfcEmisor, @NombreEmisor,
                        @RfcReceptor, @NombreReceptor, @RegimenFiscalEmisor,
                        @RegimenFiscalReceptor, @DomicilioFiscalReceptor,
                        @UsoCfdi, @LugarExpedicion, @Exportacion, @TipoComprobante,
                        @MetodoPago, @FormaPago, @Moneda, @TipoCambio,
                        @SubtotalMoneda, @DescuentoMoneda, @IvaMoneda,
                        @RetencionesMoneda, @TotalMoneda, @SubtotalMxn,
                        @IvaMxn, @TotalMxn, @SaldoPendienteMoneda,
                        @EstatusCfdi, @EstatusSat, @FechaEmision,
                        @FechaCertificacion, @FechaValidacionSat,
                        @RfcProveedorCertificacion, @XmlNombre, @XmlSha256,
                        @XmlArchivo, @Observaciones
                    );
                    SELECT LAST_INSERT_ID();";

                using MySqlCommand cmdCfdi = new MySqlCommand(sqlCfdi, conn, tx);
                cmdCfdi.Parameters.AddWithValue("@IdUsuario", (object?)comprobante.IdUsuario ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@Uuid", comprobante.Uuid);
                cmdCfdi.Parameters.AddWithValue("@VersionCfdi", string.IsNullOrWhiteSpace(comprobante.VersionCfdi) ? "4.0" : comprobante.VersionCfdi);
                cmdCfdi.Parameters.AddWithValue("@RfcEmisor", comprobante.RfcEmisor);
                cmdCfdi.Parameters.AddWithValue("@NombreEmisor", (object?)comprobante.NombreEmisor ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@RfcReceptor", comprobante.RfcReceptor);
                cmdCfdi.Parameters.AddWithValue("@NombreReceptor", (object?)comprobante.NombreReceptor ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@RegimenFiscalEmisor", (object?)comprobante.RegimenFiscalEmisor ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@RegimenFiscalReceptor", (object?)comprobante.RegimenFiscalReceptor ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@DomicilioFiscalReceptor", (object?)comprobante.DomicilioFiscalReceptor ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@UsoCfdi", (object?)comprobante.UsoCfdi ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@LugarExpedicion", (object?)comprobante.LugarExpedicion ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@Exportacion", (object?)comprobante.Exportacion ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@TipoComprobante", comprobante.TipoComprobante);
                cmdCfdi.Parameters.AddWithValue("@MetodoPago", (object?)comprobante.MetodoPago ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@FormaPago", (object?)comprobante.FormaPago ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@Moneda", string.IsNullOrWhiteSpace(comprobante.Moneda) ? "MXN" : comprobante.Moneda);
                cmdCfdi.Parameters.AddWithValue("@TipoCambio", comprobante.TipoCambio <= 0 ? 1.000000m : comprobante.TipoCambio);
                cmdCfdi.Parameters.AddWithValue("@SubtotalMoneda", comprobante.SubtotalMoneda);
                cmdCfdi.Parameters.AddWithValue("@DescuentoMoneda", comprobante.DescuentoMoneda);
                cmdCfdi.Parameters.AddWithValue("@IvaMoneda", comprobante.IvaMoneda);
                cmdCfdi.Parameters.AddWithValue("@RetencionesMoneda", comprobante.RetencionesMoneda);
                cmdCfdi.Parameters.AddWithValue("@TotalMoneda", comprobante.TotalMoneda);
                cmdCfdi.Parameters.AddWithValue("@SubtotalMxn", comprobante.SubtotalMxn);
                cmdCfdi.Parameters.AddWithValue("@IvaMxn", comprobante.IvaMxn);
                cmdCfdi.Parameters.AddWithValue("@TotalMxn", comprobante.TotalMxn);
                cmdCfdi.Parameters.AddWithValue("@SaldoPendienteMoneda", comprobante.SaldoPendienteMoneda);
                cmdCfdi.Parameters.AddWithValue("@EstatusCfdi", string.IsNullOrWhiteSpace(comprobante.EstatusCfdi) ? "VIGENTE" : comprobante.EstatusCfdi);
                cmdCfdi.Parameters.AddWithValue("@EstatusSat", string.IsNullOrWhiteSpace(comprobante.EstatusSat) ? "PENDIENTE" : comprobante.EstatusSat);
                cmdCfdi.Parameters.AddWithValue("@FechaEmision", comprobante.FechaEmision);
                cmdCfdi.Parameters.AddWithValue("@FechaCertificacion", (object?)comprobante.FechaCertificacion ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@FechaValidacionSat", (object?)comprobante.FechaValidacionSat ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@RfcProveedorCertificacion", (object?)comprobante.RfcProveedorCertificacion ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@XmlNombre", (object?)comprobante.XmlNombre ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@XmlSha256", (object?)comprobante.XmlSha256 ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@XmlArchivo", (object?)comprobante.XmlArchivo ?? DBNull.Value);
                cmdCfdi.Parameters.AddWithValue("@Observaciones", (object?)comprobante.Observaciones ?? DBNull.Value);

                int idCfdi = Convert.ToInt32(cmdCfdi.ExecuteScalar());

                Dictionary<int, int> mapaConceptos = new Dictionary<int, int>();

                if (conceptos != null)
                {
                    string sqlConcepto = @"
                        INSERT INTO cfdi_conceptos (
                            ID_CFDI, NUMERO_CONCEPTO, CLAVE_PRODUCTO_SERVICIO,
                            CLAVE_UNIDAD, DESCRIPCION, CANTIDAD, VALOR_UNITARIO,
                            IMPORTE, DESCUENTO, OBJETO_IMPUESTO
                        )
                        VALUES (
                            @IdCfdi, @NumeroConcepto, @ClaveProdServ,
                            @ClaveUnidad, @Descripcion, @Cantidad, @ValorUnitario,
                            @Importe, @Descuento, @ObjetoImpuesto
                        );
                        SELECT LAST_INSERT_ID();";

                    foreach (CfdiConcepto concepto in conceptos)
                    {
                        using MySqlCommand cmdCon = new MySqlCommand(sqlConcepto, conn, tx);
                        cmdCon.Parameters.AddWithValue("@IdCfdi", idCfdi);
                        cmdCon.Parameters.AddWithValue("@NumeroConcepto", concepto.NumeroConcepto);
                        cmdCon.Parameters.AddWithValue("@ClaveProdServ", concepto.ClaveProductoServicio);
                        cmdCon.Parameters.AddWithValue("@ClaveUnidad", concepto.ClaveUnidad);
                        cmdCon.Parameters.AddWithValue("@Descripcion", concepto.Descripcion);
                        cmdCon.Parameters.AddWithValue("@Cantidad", concepto.Cantidad);
                        cmdCon.Parameters.AddWithValue("@ValorUnitario", concepto.ValorUnitario);
                        cmdCon.Parameters.AddWithValue("@Importe", concepto.Importe);
                        cmdCon.Parameters.AddWithValue("@Descuento", concepto.Descuento);
                        cmdCon.Parameters.AddWithValue("@ObjetoImpuesto", concepto.ObjetoImpuesto);

                        int idConceptoInsertado = Convert.ToInt32(cmdCon.ExecuteScalar());
                        mapaConceptos[concepto.NumeroConcepto] = idConceptoInsertado;
                    }
                }

                if (impuestos != null)
                {
                    string sqlImpuesto = @"
                        INSERT INTO cfdi_impuestos (
                            ID_CONCEPTO, TIPO_IMPUESTO, IMPUESTO,
                            TIPO_FACTOR, TASA_CUOTA, BASE, IMPORTE
                        )
                        VALUES (
                            @IdConcepto, @TipoImpuesto, @Impuesto,
                            @TipoFactor, @TasaCuota, @Base, @Importe
                        );";

                    foreach (CfdiImpuesto imp in impuestos)
                    {
                        int idConceptoDestino = mapaConceptos.TryGetValue(imp.IdConcepto, out int idMap)
                        ? idMap
                        : (mapaConceptos.Count > 0 ? mapaConceptos.Values.First() : 0);

                        if (idConceptoDestino <= 0)
                            throw new InvalidOperationException("No se pudo asociar el impuesto a un concepto de CFDI.");

                        using MySqlCommand cmdImp = new MySqlCommand(sqlImpuesto, conn, tx);
                        cmdImp.Parameters.AddWithValue("@IdConcepto", idConceptoDestino);
                        cmdImp.Parameters.AddWithValue("@TipoImpuesto", imp.TipoImpuesto);
                        cmdImp.Parameters.AddWithValue("@Impuesto", imp.Impuesto);
                        cmdImp.Parameters.AddWithValue("@TipoFactor", imp.TipoFactor);
                        cmdImp.Parameters.AddWithValue("@TasaCuota", (object?)imp.TasaCuota ?? DBNull.Value);
                        cmdImp.Parameters.AddWithValue("@Base", imp.Base);
                        cmdImp.Parameters.AddWithValue("@Importe", (object?)imp.Importe ?? DBNull.Value);
                        cmdImp.ExecuteNonQuery();
                    }
                }

                if (relaciones != null)
                {
                    string sqlRel = @"
                        INSERT INTO relacion_cfdi (
                            ID_CFDI_ORIGEN, ID_CFDI_RELACIONADO, TIPO_RELACION
                        )
                        VALUES (
                            @IdOrigen, @IdRelacionado, @TipoRelacion
                        );";

                    foreach (RelacionCfdi rel in relaciones)
                    {
                        using MySqlCommand cmdRel = new MySqlCommand(sqlRel, conn, tx);
                        cmdRel.Parameters.AddWithValue("@IdOrigen", idCfdi);
                        cmdRel.Parameters.AddWithValue("@IdRelacionado", rel.IdCfdiRelacionado);
                        cmdRel.Parameters.AddWithValue("@TipoRelacion", rel.TipoRelacion);
                        cmdRel.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return idCfdi;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public ComprobanteFiscal? ObtenerPorId(int idCfdi)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM comprobantes_fiscales WHERE ID_CFDI = @IdCfdi LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@IdCfdi", idCfdi);

            using MySqlDataReader r = cmd.ExecuteReader();
            return r.Read() ? MapearComprobante(r) : null;
        }

        public ComprobanteFiscal? ObtenerPorUuid(string uuid)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM comprobantes_fiscales WHERE UUID = @Uuid LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@Uuid", uuid);

            using MySqlDataReader r = cmd.ExecuteReader();
            return r.Read() ? MapearComprobante(r) : null;
        }

        public void RegistrarPagoCfdi(
            int idPago,
            int idDocumento,
            int parcialidad,
            decimal monto,
            decimal tipoCambio,
            decimal montoMxn,
            decimal diferenciaCambiariaMxn,
            DateTime? fechaPago = null)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand("SP_REGISTRAR_PAGO_CFDI", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_id_pago", idPago);
            cmd.Parameters.AddWithValue("@p_id_documento", idDocumento);
            cmd.Parameters.AddWithValue("@p_parcialidad", parcialidad);
            cmd.Parameters.AddWithValue("@p_monto", monto);
            cmd.Parameters.AddWithValue("@p_tipo_cambio", tipoCambio);
            cmd.Parameters.AddWithValue("@p_monto_mxn", montoMxn);
            cmd.Parameters.AddWithValue("@p_diferencia", diferenciaCambiariaMxn);
            cmd.Parameters.AddWithValue("@p_fecha", (object?)fechaPago ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void ActualizarEstatusSat(int idCfdi, string estatusSat, int idUsuario)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            using MySqlCommand cmd = new MySqlCommand("SP_ACTUALIZAR_ESTATUS_SAT", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_id_cfdi", idCfdi);
            cmd.Parameters.AddWithValue("@p_estatus", estatusSat);
            cmd.Parameters.AddWithValue("@p_usuario", idUsuario);
            cmd.ExecuteNonQuery();
        }

        private static ComprobanteFiscal MapearComprobante(MySqlDataReader r)
        {
            return new ComprobanteFiscal
            {
                IdCfdi = Convert.ToInt32(r["ID_CFDI"]),
                IdUsuario = r["ID_USUARIO"] == DBNull.Value ? null : Convert.ToInt32(r["ID_USUARIO"]),
                Uuid = r["UUID"].ToString() ?? string.Empty,
                VersionCfdi = r["VERSION_CFDI"].ToString() ?? "4.0",
                RfcEmisor = r["RFC_EMISOR"].ToString() ?? string.Empty,
                NombreEmisor = r["NOMBRE_EMISOR"] == DBNull.Value ? null : r["NOMBRE_EMISOR"].ToString(),
                RfcReceptor = r["RFC_RECEPTOR"].ToString() ?? string.Empty,
                NombreReceptor = r["NOMBRE_RECEPTOR"] == DBNull.Value ? null : r["NOMBRE_RECEPTOR"].ToString(),
                RegimenFiscalEmisor = r["REGIMEN_FISCAL_EMISOR"] == DBNull.Value ? null : r["REGIMEN_FISCAL_EMISOR"].ToString(),
                RegimenFiscalReceptor = r["REGIMEN_FISCAL_RECEPTOR"] == DBNull.Value ? null : r["REGIMEN_FISCAL_RECEPTOR"].ToString(),
                DomicilioFiscalReceptor = r["DOMICILIO_FISCAL_RECEPTOR"] == DBNull.Value ? null : r["DOMICILIO_FISCAL_RECEPTOR"].ToString(),
                UsoCfdi = r["USO_CFDI"] == DBNull.Value ? null : r["USO_CFDI"].ToString(),
                LugarExpedicion = r["LUGAR_EXPEDICION"] == DBNull.Value ? null : r["LUGAR_EXPEDICION"].ToString(),
                Exportacion = r["EXPORTACION"] == DBNull.Value ? null : r["EXPORTACION"].ToString(),
                TipoComprobante = r["TIPO_COMPROBANTE"].ToString() ?? string.Empty,
                MetodoPago = r["METODO_PAGO"] == DBNull.Value ? null : r["METODO_PAGO"].ToString(),
                FormaPago = r["FORMA_PAGO"] == DBNull.Value ? null : r["FORMA_PAGO"].ToString(),
                Moneda = r["MONEDA"].ToString() ?? "MXN",
                TipoCambio = Convert.ToDecimal(r["TIPO_CAMBIO"]),
                SubtotalMoneda = Convert.ToDecimal(r["SUBTOTAL_MONEDA"]),
                DescuentoMoneda = Convert.ToDecimal(r["DESCUENTO_MONEDA"]),
                IvaMoneda = Convert.ToDecimal(r["IVA_MONEDA"]),
                RetencionesMoneda = Convert.ToDecimal(r["RETENCIONES_MONEDA"]),
                TotalMoneda = Convert.ToDecimal(r["TOTAL_MONEDA"]),
                SubtotalMxn = Convert.ToDecimal(r["SUBTOTAL_MXN"]),
                IvaMxn = Convert.ToDecimal(r["IVA_MXN"]),
                TotalMxn = Convert.ToDecimal(r["TOTAL_MXN"]),
                SaldoPendienteMoneda = Convert.ToDecimal(r["SALDO_PENDIENTE_MONEDA"]),
                EstatusCfdi = r["ESTATUS_CFDI"].ToString() ?? "VIGENTE",
                EstatusSat = r["ESTATUS_SAT"].ToString() ?? "PENDIENTE",
                FechaEmision = Convert.ToDateTime(r["FECHA_EMISION"]),
                FechaCertificacion = r["FECHA_CERTIFICACION"] == DBNull.Value ? null : Convert.ToDateTime(r["FECHA_CERTIFICACION"]),
                FechaValidacionSat = r["FECHA_VALIDACION_SAT"] == DBNull.Value ? null : Convert.ToDateTime(r["FECHA_VALIDACION_SAT"]),
                RfcProveedorCertificacion = r["RFC_PROVEEDOR_CERTIFICACION"] == DBNull.Value ? null : r["RFC_PROVEEDOR_CERTIFICACION"].ToString(),
                XmlNombre = r["XML_NOMBRE"] == DBNull.Value ? null : r["XML_NOMBRE"].ToString(),
                XmlSha256 = r["XML_SHA256"] == DBNull.Value ? null : r["XML_SHA256"].ToString(),
                XmlArchivo = r["XML_ARCHIVO"] == DBNull.Value ? null : (byte[])r["XML_ARCHIVO"],
                Observaciones = r["OBSERVACIONES"] == DBNull.Value ? null : r["OBSERVACIONES"].ToString()
            };
        }
        public IEnumerable<ComprobanteFiscal> ListarComprobantes(
            string? busqueda = null,
            string? tipoComprobante = null,
            string? estatusCfdi = null,
            string? estatusSat = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            List<ComprobanteFiscal> lista = new List<ComprobanteFiscal>();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT *
                FROM comprobantes_fiscales
                WHERE (@Busqueda IS NULL OR @Busqueda = ''
                       OR UUID COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%')
                       OR RFC_EMISOR COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%')
                       OR NOMBRE_EMISOR COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%')
                       OR RFC_RECEPTOR COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%')
                       OR NOMBRE_RECEPTOR COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%'))
                  AND (@Tipo IS NULL OR @Tipo = '' OR @Tipo = 'TODOS' OR TIPO_COMPROBANTE = @Tipo COLLATE utf8mb4_unicode_ci)
                  AND (@EstatusCfdi IS NULL OR @EstatusCfdi = '' OR @EstatusCfdi = 'TODOS' OR ESTATUS_CFDI = @EstatusCfdi COLLATE utf8mb4_unicode_ci)
                  AND (@EstatusSat IS NULL OR @EstatusSat = '' OR @EstatusSat = 'TODOS' OR ESTATUS_SAT = @EstatusSat COLLATE utf8mb4_unicode_ci)
                  AND (@FechaDesde IS NULL OR FECHA_EMISION >= @FechaDesde)
                  AND (@FechaHasta IS NULL OR FECHA_EMISION < DATE_ADD(@FechaHasta, INTERVAL 1 DAY))
                ORDER BY FECHA_EMISION DESC, ID_CFDI DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Busqueda", string.IsNullOrWhiteSpace(busqueda) ? DBNull.Value : busqueda.Trim());
            cmd.Parameters.AddWithValue("@Tipo", string.IsNullOrWhiteSpace(tipoComprobante) ? DBNull.Value : tipoComprobante.Trim());
            cmd.Parameters.AddWithValue("@EstatusCfdi", string.IsNullOrWhiteSpace(estatusCfdi) ? DBNull.Value : estatusCfdi.Trim());
            cmd.Parameters.AddWithValue("@EstatusSat", string.IsNullOrWhiteSpace(estatusSat) ? DBNull.Value : estatusSat.Trim());
            cmd.Parameters.AddWithValue("@FechaDesde", fechaDesde.HasValue ? fechaDesde.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@FechaHasta", fechaHasta.HasValue ? fechaHasta.Value.Date : DBNull.Value);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(MapearComprobante(r));
            }

            return lista;
        }

        public IEnumerable<CfdiConcepto> ObtenerConceptosPorCfdi(int idCfdi)
        {
            List<CfdiConcepto> lista = new List<CfdiConcepto>();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT ID_CONCEPTO, ID_CFDI, NUMERO_CONCEPTO, CLAVE_PRODUCTO_SERVICIO,
                       CLAVE_UNIDAD, DESCRIPCION, CANTIDAD, VALOR_UNITARIO,
                       IMPORTE, DESCUENTO, OBJETO_IMPUESTO
                FROM cfdi_conceptos
                WHERE ID_CFDI = @IdCfdi
                ORDER BY NUMERO_CONCEPTO ASC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCfdi", idCfdi);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new CfdiConcepto
                {
                    IdConcepto = Convert.ToInt32(r["ID_CONCEPTO"]),
                    IdCfdi = Convert.ToInt32(r["ID_CFDI"]),
                    NumeroConcepto = Convert.ToInt32(r["NUMERO_CONCEPTO"]),
                    ClaveProductoServicio = r["CLAVE_PRODUCTO_SERVICIO"].ToString() ?? string.Empty,
                    ClaveUnidad = r["CLAVE_UNIDAD"].ToString() ?? string.Empty,
                    Descripcion = r["DESCRIPCION"].ToString() ?? string.Empty,
                    Cantidad = Convert.ToDecimal(r["CANTIDAD"]),
                    ValorUnitario = Convert.ToDecimal(r["VALOR_UNITARIO"]),
                    Importe = Convert.ToDecimal(r["IMPORTE"]),
                    Descuento = Convert.ToDecimal(r["DESCUENTO"]),
                    ObjetoImpuesto = r["OBJETO_IMPUESTO"].ToString() ?? string.Empty
                });
            }

            return lista;
        }

        public IEnumerable<CfdiImpuesto> ObtenerImpuestosPorCfdi(int idCfdi)
        {
            List<CfdiImpuesto> lista = new List<CfdiImpuesto>();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT i.ID_IMPUESTO, i.ID_CONCEPTO, i.TIPO_IMPUESTO, i.IMPUESTO,
                       i.TIPO_FACTOR, i.TASA_CUOTA, i.BASE, i.IMPORTE
                FROM cfdi_impuestos i
                INNER JOIN cfdi_conceptos c ON c.ID_CONCEPTO = i.ID_CONCEPTO
                WHERE c.ID_CFDI = @IdCfdi
                ORDER BY c.NUMERO_CONCEPTO ASC, i.ID_IMPUESTO ASC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCfdi", idCfdi);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new CfdiImpuesto
                {
                    IdImpuesto = Convert.ToInt32(r["ID_IMPUESTO"]),
                    IdConcepto = Convert.ToInt32(r["ID_CONCEPTO"]),
                    TipoImpuesto = r["TIPO_IMPUESTO"].ToString() ?? string.Empty,
                    Impuesto = r["IMPUESTO"].ToString() ?? string.Empty,
                    TipoFactor = r["TIPO_FACTOR"].ToString() ?? string.Empty,
                    TasaCuota = r["TASA_CUOTA"] == DBNull.Value ? null : Convert.ToDecimal(r["TASA_CUOTA"]),
                    Base = Convert.ToDecimal(r["BASE"]),
                    Importe = r["IMPORTE"] == DBNull.Value ? null : Convert.ToDecimal(r["IMPORTE"])
                });
            }

            return lista;
        }

        public void CancelarComprobante(int idCfdi, int idUsuario, string? motivo = null)
        {
            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                UPDATE comprobantes_fiscales
                SET ESTATUS_CFDI = 'CANCELADO',
                    SALDO_PENDIENTE_MONEDA = 0.00,
                    OBSERVACIONES = CASE
                        WHEN @Motivo IS NULL OR @Motivo = '' THEN OBSERVACIONES
                        WHEN OBSERVACIONES IS NULL OR OBSERVACIONES = '' THEN @Motivo
                        ELSE CONCAT(OBSERVACIONES, ' | ', @Motivo)
                    END
                WHERE ID_CFDI = @IdCfdi;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCfdi", idCfdi);
            cmd.Parameters.AddWithValue("@Motivo", string.IsNullOrWhiteSpace(motivo) ? DBNull.Value : motivo.Trim());
            cmd.ExecuteNonQuery();
        }
        public IEnumerable<AplicacionPagoCFDI> ObtenerAplicacionesPago(int? idCfdiDocumento = null)
        {
            List<AplicacionPagoCFDI> lista = new List<AplicacionPagoCFDI>();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT ID_APLICACION, ID_CFDI_PAGO, ID_CFDI_DOCUMENTO,
                       NUMERO_PARCIALIDAD, SALDO_ANTERIOR_MONEDA, MONTO_PAGADO_MONEDA,
                       SALDO_INSOLUTO_MONEDA, TIPO_CAMBIO_PAGO, MONTO_PAGADO_MXN,
                       DIFERENCIA_CAMBIARIA_MXN, FECHA_PAGO
                FROM aplicacion_pagos_cfdi
                WHERE (@IdDoc IS NULL OR ID_CFDI_DOCUMENTO = @IdDoc)
                ORDER BY FECHA_PAGO DESC, NUMERO_PARCIALIDAD DESC, ID_APLICACION DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdDoc", idCfdiDocumento.HasValue ? idCfdiDocumento.Value : DBNull.Value);

            using MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new AplicacionPagoCFDI
                {
                    IdAplicacion = Convert.ToInt32(r["ID_APLICACION"]),
                    IdCfdiPago = Convert.ToInt32(r["ID_CFDI_PAGO"]),
                    IdCfdiDocumento = Convert.ToInt32(r["ID_CFDI_DOCUMENTO"]),
                    NumeroParcialidad = Convert.ToInt32(r["NUMERO_PARCIALIDAD"]),
                    SalarioAnteriorMoneda = Convert.ToDecimal(r["SALDO_ANTERIOR_MONEDA"]),
                    MontoPagadoMoneda = Convert.ToDecimal(r["MONTO_PAGADO_MONEDA"]),
                    SaldoInsolutoMoneda = Convert.ToDecimal(r["SALDO_INSOLUTO_MONEDA"]),
                    TipoCambioPago = Convert.ToDecimal(r["TIPO_CAMBIO_PAGO"]),
                    MontoPagadoMxn = Convert.ToDecimal(r["MONTO_PAGADO_MXN"]),
                    DiferenciaCambiariaMxn = Convert.ToDecimal(r["DIFERENCIA_CAMBIARIA_MXN"]),
                    FechaPago = Convert.ToDateTime(r["FECHA_PAGO"])
                });
            }

            return lista;
        }

        public DataTable ListarControlCfdiPagos(string? busqueda = null)
        {
            DataTable tabla = new DataTable();

            using MySqlConnection conn = ConexionSQL.CrearConexion("APP");
            conn.Open();

            string sql = @"
                SELECT *
                FROM vw_control_cfdi_pagos
                WHERE (@Busqueda IS NULL OR @Busqueda = ''
                       OR UUID COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%')
                       OR RFC_EMISOR COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%')
                       OR RFC_RECEPTOR COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', @Busqueda COLLATE utf8mb4_unicode_ci, '%'))
                ORDER BY FECHA_EMISION DESC, ID_CFDI DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Busqueda", string.IsNullOrWhiteSpace(busqueda) ? DBNull.Value : busqueda.Trim());

            using MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(tabla);
            return tabla;
        }
    }
}
