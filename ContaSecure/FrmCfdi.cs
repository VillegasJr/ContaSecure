using Core.Clases;
using Core.Clases.SubServicios;
using Core.Interfazes;
using Core.Logs;
using Core.Repositorios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ContaSecure
{
    public partial class FrmCfdi : Form
    {
        private readonly ICfdiRepositorio _cfdiRepo;

        private TextBox TxtBuscar => textBox1;
        private ComboBox CmbTipoComprobante => comboBox1;
        private ComboBox CmbEstatusCfdi => comboBox2;
        private ComboBox CmbEstatusSat => comboBox3;
        private DateTimePicker DtpFechaDesde => dateTimePicker1;
        private DateTimePicker DtpFechaHasta => dateTimePicker2;
        private Label LblResumen => lblResumenCfdi;
        private DataGridView DgvCfdi => dataGridView1;
        private DataGridView DgvConceptos => dgvConceptos;
        private DataGridView DgvImpuestos => dgvImpuestos;

        public FrmCfdi()
        {
            InitializeComponent();
            _cfdiRepo = new CfdiRepositorio();
        }

        private void FrmCfdi_Load(object sender, EventArgs e)
        {
            if (!SesionActual.HaySesionActiva || SesionActual.UsuarioActivo == null)
            {
                Close();
                return;
            }

            ConfigurarControles();
            LimpiarDetalleCfdi();
            CargarComprobantes();
        }

        private void ConfigurarControles()
        {
            CmbTipoComprobante.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbTipoComprobante.Items.Clear();
            CmbTipoComprobante.Items.AddRange(new object[] { "TODOS", "I", "E", "P", "N", "T" });
            CmbTipoComprobante.SelectedIndex = 0;

            CmbEstatusCfdi.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbEstatusCfdi.Items.Clear();
            CmbEstatusCfdi.Items.AddRange(new object[] { "TODOS", "VIGENTE", "CANCELADO" });
            CmbEstatusCfdi.SelectedIndex = 0;

            CmbEstatusSat.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbEstatusSat.Items.Clear();
            CmbEstatusSat.Items.AddRange(new object[]
            {
                "TODOS", "PENDIENTE", "VIGENTE", "CANCELADO", "NO_ENCONTRADO", "ERROR_VALIDACION"
            });
            CmbEstatusSat.SelectedIndex = 0;

            DtpFechaHasta.Value = DateTime.Today;
            DtpFechaDesde.Value = DateTime.Today.AddMonths(-1);

            ConfigurarGridSoloLectura(DgvCfdi);
            ConfigurarGridSoloLectura(DgvConceptos);
            ConfigurarGridSoloLectura(DgvImpuestos);
        }

        private static void ConfigurarGridSoloLectura(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv.DataError -= Grid_DataError;
            dgv.DataError += Grid_DataError;
        }

        private static void Grid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void CargarComprobantes()
        {
            try
            {
                var lista = _cfdiRepo.ListarComprobantes(
                    busqueda: TxtBuscar.Text,
                    tipoComprobante: CmbTipoComprobante.SelectedItem?.ToString(),
                    estatusCfdi: CmbEstatusCfdi.SelectedItem?.ToString(),
                    estatusSat: CmbEstatusSat.SelectedItem?.ToString(),
                    fechaDesde: DtpFechaDesde.Value.Date,
                    fechaHasta: DtpFechaHasta.Value.Date
                ).ToList();

                DgvCfdi.DataSource = null;
                DgvCfdi.DataSource = lista;
                OcultarColumnasTecnicasCfdi();
                ConfigurarColumnasGrids();

                decimal totalMxn = lista.Where(x => x.EstatusCfdi == "VIGENTE").Sum(x => x.TotalMxn);
                decimal saldoPendiente = lista.Where(x => x.EstatusCfdi == "VIGENTE").Sum(x => x.SaldoPendienteMoneda);
                LblResumen.Text = $"CFDIs: {lista.Count} | Total MXN: {totalMxn:N2} | Saldo: {saldoPendiente:N2}";

                if (lista.Count == 0)
                    LimpiarDetalleCfdi();
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmCfdi.CargarComprobantes", "No se pudieron cargar los comprobantes CFDI.");
            }
        }

        private void OcultarColumnasTecnicasCfdi()
        {
            if (DgvCfdi.Columns.Contains("XmlArchivo"))
                DgvCfdi.Columns.Remove("XmlArchivo");

            string[] ocultar =
            {
        "IdUsuario", "XmlSha256", "RegimenFiscalEmisor",
        "RegimenFiscalReceptor", "DomicilioFiscalReceptor", "LugarExpedicion",
        "Exportacion", "RfcProveedorCertificacion", "FechaValidacionSat", "Observaciones"
    };

            foreach (string col in ocultar)
            {
                if (DgvCfdi.Columns.Contains(col))
                    DgvCfdi.Columns[col].Visible = false;
            }
        }

        private void btnImportarXml_Click(object sender, EventArgs e)
        {
            try
            {
                using var ofd = new OpenFileDialog
                {
                    Filter = "Archivos XML (*.xml)|*.xml",
                    Title = "Seleccionar comprobante CFDI (XML)"
                };

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                byte[] bytesXml = File.ReadAllBytes(ofd.FileName);
                string sha256 = Convert.ToHexString(SHA256.HashData(bytesXml)).ToLowerInvariant();
                string nombreArchivo = Path.GetFileName(ofd.FileName);

                var (cfdi, conceptos, impuestos) = ParsearXmlCfdi(bytesXml, nombreArchivo, sha256);

                var existente = _cfdiRepo.ObtenerPorUuid(cfdi.Uuid);
                if (existente != null)
                {
                    MessageBox.Show(
                        $"El UUID {cfdi.Uuid} ya está registrado en el sistema.",
                        "CFDI duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int idGenerado = _cfdiRepo.RegistrarComprobante(cfdi, conceptos, impuestos);

                MessageBox.Show(
                    $"CFDI importado correctamente (ID #{idGenerado} - UUID: {cfdi.Uuid}).",
                    "Importación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CargarComprobantes();
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmCfdi.btnImportarXml_Click", "No se pudo importar el archivo XML.");
            }
        }

        private (ComprobanteFiscal cfdi, List<CfdiConcepto> conceptos, List<CfdiImpuesto> impuestos) ParsearXmlCfdi(
            byte[] bytesXml,
            string nombreArchivo,
            string sha256)
        {
            using var ms = new MemoryStream(bytesXml);
            XDocument doc = XDocument.Load(ms);
            XElement root = doc.Root ?? throw new InvalidOperationException("El archivo XML está vacío.");

            XNamespace cfdiNs = root.GetDefaultNamespace();
            if (string.IsNullOrWhiteSpace(cfdiNs.NamespaceName))
                cfdiNs = "http://www.sat.gob.mx/cfd/4";

            XNamespace tfdNs = "http://www.sat.gob.mx/TimbreFiscalDigital";

            XElement emisor = root.Element(cfdiNs + "Emisor")
                ?? throw new InvalidOperationException("El XML no contiene el nodo Emisor.");
            XElement receptor = root.Element(cfdiNs + "Receptor")
                ?? throw new InvalidOperationException("El XML no contiene el nodo Receptor.");
            XElement timbre = root.Descendants(tfdNs + "TimbreFiscalDigital").FirstOrDefault()
                ?? throw new InvalidOperationException("El XML no contiene TimbreFiscalDigital (UUID).");

            string uuid = (string?)timbre.Attribute("UUID")
                ?? throw new InvalidOperationException("El TimbreFiscalDigital no tiene UUID.");

            string moneda = ((string?)root.Attribute("Moneda") ?? "MXN").ToUpperInvariant();
            decimal tipoCambio = ParseDecimal((string?)root.Attribute("TipoCambio"), 1.000000m);
            if (tipoCambio <= 0) tipoCambio = 1.000000m;

            decimal subtotal = ParseDecimal((string?)root.Attribute("SubTotal"), 0m);
            decimal descuento = ParseDecimal((string?)root.Attribute("Descuento"), 0m);
            decimal total = ParseDecimal((string?)root.Attribute("Total"), 0m);

            XElement? impuestosGlobales = root.Element(cfdiNs + "Impuestos");
            decimal totalTrasladados = ParseDecimal((string?)impuestosGlobales?.Attribute("TotalImpuestosTrasladados"), 0m);
            decimal totalRetenidos = ParseDecimal((string?)impuestosGlobales?.Attribute("TotalImpuestosRetenidos"), 0m);

            string tipoComp = ((string?)root.Attribute("TipoDeComprobante") ?? "I").ToUpperInvariant();
            string? metodoPago = ((string?)root.Attribute("MetodoPago"))?.ToUpperInvariant();

            var comprobante = new ComprobanteFiscal
            {
                IdUsuario = SesionActual.UsuarioActivo?.IdUsuario,
                Uuid = uuid.ToUpperInvariant(),
                VersionCfdi = (string?)root.Attribute("Version") ?? "4.0",
                RfcEmisor = ((string?)emisor.Attribute("Rfc") ?? string.Empty).ToUpperInvariant(),
                NombreEmisor = (string?)emisor.Attribute("Nombre"),
                RfcReceptor = ((string?)receptor.Attribute("Rfc") ?? string.Empty).ToUpperInvariant(),
                NombreReceptor = (string?)receptor.Attribute("Nombre"),
                RegimenFiscalEmisor = (string?)emisor.Attribute("RegimenFiscal"),
                RegimenFiscalReceptor = (string?)receptor.Attribute("RegimenFiscalReceptor"),
                DomicilioFiscalReceptor = (string?)receptor.Attribute("DomicilioFiscalReceptor"),
                UsoCfdi = (string?)receptor.Attribute("UsoCFDI"),
                LugarExpedicion = (string?)root.Attribute("LugarExpedicion"),
                Exportacion = (string?)root.Attribute("Exportacion"),
                TipoComprobante = tipoComp,
                MetodoPago = metodoPago,
                FormaPago = (string?)root.Attribute("FormaPago"),
                Moneda = moneda,
                TipoCambio = tipoCambio,
                SubtotalMoneda = subtotal,
                DescuentoMoneda = descuento,
                IvaMoneda = totalTrasladados,
                RetencionesMoneda = totalRetenidos,
                TotalMoneda = total,
                SubtotalMxn = Math.Round(subtotal * tipoCambio, 2),
                IvaMxn = Math.Round(totalTrasladados * tipoCambio, 2),
                TotalMxn = Math.Round(total * tipoCambio, 2),
                SaldoPendienteMoneda = (tipoComp == "I" && metodoPago == "PPD") ? total : 0.00m,
                EstatusCfdi = "VIGENTE",
                EstatusSat = "PENDIENTE",
                FechaEmision = ParseDateTime((string?)root.Attribute("Fecha"), DateTime.Now),
                FechaCertificacion = ParseNullableDateTime((string?)timbre.Attribute("FechaTimbrado")),
                RfcProveedorCertificacion = (string?)timbre.Attribute("RfcProvCertif"),
                XmlNombre = nombreArchivo,
                XmlSha256 = sha256,
                XmlArchivo = bytesXml
            };

            List<CfdiConcepto> listaConceptos = new List<CfdiConcepto>();
            List<CfdiImpuesto> listaImpuestos = new List<CfdiImpuesto>();

            int numConcepto = 1;
            foreach (XElement cElem in root.Descendants(cfdiNs + "Concepto"))
            {
                listaConceptos.Add(new CfdiConcepto
                {
                    NumeroConcepto = numConcepto,
                    ClaveProductoServicio = (string?)cElem.Attribute("ClaveProdServ") ?? "01010101",
                    ClaveUnidad = (string?)cElem.Attribute("ClaveUnidad") ?? "ACT",
                    Descripcion = (string?)cElem.Attribute("Descripcion") ?? "Sin descripción",
                    Cantidad = ParseDecimal((string?)cElem.Attribute("Cantidad"), 1m),
                    ValorUnitario = ParseDecimal((string?)cElem.Attribute("ValorUnitario"), 0m),
                    Importe = ParseDecimal((string?)cElem.Attribute("Importe"), 0m),
                    Descuento = ParseDecimal((string?)cElem.Attribute("Descuento"), 0m),
                    ObjetoImpuesto = (string?)cElem.Attribute("ObjetoImp") ?? "02"
                });

                foreach (XElement tras in cElem.Descendants(cfdiNs + "Traslado"))
                {
                    listaImpuestos.Add(new CfdiImpuesto
                    {
                        IdConcepto = numConcepto,
                        TipoImpuesto = "TRASLADO",
                        Impuesto = (string?)tras.Attribute("Impuesto") ?? "002",
                        TipoFactor = ((string?)tras.Attribute("TipoFactor") ?? "TASA").ToUpperInvariant(),
                        TasaCuota = ParseNullableDecimal((string?)tras.Attribute("TasaOCuota")),
                        Base = ParseDecimal((string?)tras.Attribute("Base"), 0m),
                        Importe = ParseNullableDecimal((string?)tras.Attribute("Importe"))
                    });
                }

                foreach (XElement ret in cElem.Descendants(cfdiNs + "Retencion"))
                {
                    listaImpuestos.Add(new CfdiImpuesto
                    {
                        IdConcepto = numConcepto,
                        TipoImpuesto = "RETENCION",
                        Impuesto = (string?)ret.Attribute("Impuesto") ?? "002",
                        TipoFactor = ((string?)ret.Attribute("TipoFactor") ?? "TASA").ToUpperInvariant(),
                        TasaCuota = ParseNullableDecimal((string?)ret.Attribute("TasaOCuota")),
                        Base = ParseDecimal((string?)ret.Attribute("Base"), 0m),
                        Importe = ParseNullableDecimal((string?)ret.Attribute("Importe"))
                    });
                }

                numConcepto++;
            }

            return (comprobante, listaConceptos, listaImpuestos);
        }

        private void btnExportarXml_Click(object sender, EventArgs e)
        {
            try
            {
                if (DgvCfdi.CurrentRow?.DataBoundItem is not ComprobanteFiscal cfdi)
                {
                    MessageBox.Show("Selecciona un comprobante de la lista.", "Sin selección",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ComprobanteFiscal? completo = _cfdiRepo.ObtenerPorId(cfdi.IdCfdi);
                if (completo?.XmlArchivo == null || completo.XmlArchivo.Length == 0)
                {
                    MessageBox.Show("Este comprobante no tiene archivo XML almacenado en la base de datos.",
                        "Sin archivo XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var sfd = new SaveFileDialog
                {
                    Filter = "Archivos XML (*.xml)|*.xml",
                    FileName = string.IsNullOrWhiteSpace(completo.XmlNombre)
                        ? $"{completo.Uuid}.xml"
                        : completo.XmlNombre
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, completo.XmlArchivo);
                    MessageBox.Show("XML exportado correctamente.", "Exportar XML",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmCfdi.btnExportarXml_Click", "No se pudo exportar el XML.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e) => CargarComprobantes();

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            TxtBuscar.Clear();
            CmbTipoComprobante.SelectedIndex = 0;
            CmbEstatusCfdi.SelectedIndex = 0;
            CmbEstatusSat.SelectedIndex = 0;
            DtpFechaHasta.Value = DateTime.Today;
            DtpFechaDesde.Value = DateTime.Today.AddMonths(-1);
            CargarComprobantes();
        }

        private void btnRefrescar_Click(object sender, EventArgs e) => CargarComprobantes();

        private void btnValidarSat_Click(object sender, EventArgs e)
        {
            try
            {
                if (DgvCfdi.CurrentRow?.DataBoundItem is not ComprobanteFiscal cfdi)
                {
                    MessageBox.Show("Selecciona un comprobante para validar.", "Sin selección",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idUsuario = SesionActual.UsuarioActivo!.IdUsuario;
                string nuevoEstatus = cfdi.EstatusCfdi == "CANCELADO" ? "CANCELADO" : "VIGENTE";

                _cfdiRepo.ActualizarEstatusSat(cfdi.IdCfdi, nuevoEstatus, idUsuario);
                MessageBox.Show($"Estatus SAT actualizado a {nuevoEstatus}.", "Validación SAT",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarComprobantes();
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmCfdi.btnValidarSat_Click", "No se pudo actualizar el estatus SAT.");
            }
        }

        private void btnCancelarCfdi_Click(object sender, EventArgs e)
        {
            try
            {
                if (DgvCfdi.CurrentRow?.DataBoundItem is not ComprobanteFiscal cfdi)
                {
                    MessageBox.Show("Selecciona un comprobante para cancelar.", "Sin selección",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cfdi.EstatusCfdi == "CANCELADO")
                {
                    MessageBox.Show("Este comprobante ya se encuentra CANCELADO.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var resp = MessageBox.Show(
                    $"¿Deseas marcar el CFDI {cfdi.Uuid} como CANCELADO?",
                    "Confirmar cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resp != DialogResult.Yes)
                    return;

                int idUsuario = SesionActual.UsuarioActivo!.IdUsuario;
                _cfdiRepo.CancelarComprobante(cfdi.IdCfdi, idUsuario, "Cancelado desde gestión CFDI");
                CargarComprobantes();
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmCfdi.btnCancelarCfdi_Click", "No se pudo cancelar el comprobante.");
            }
        }

        private void btnVolver_Click(object sender, EventArgs e) => Close();

        private void dgvCfdi_SelectionChanged(object sender, EventArgs e)
        {
            if (DgvCfdi.CurrentRow?.DataBoundItem is not ComprobanteFiscal cfdi)
            {
                LimpiarDetalleCfdi();
                return;
            }

            try
            {
                lblDetalleUuid.Text = $"UUID: {cfdi.Uuid}";
                lblDetalleEmisor.Text = $"Emisor: {cfdi.RfcEmisor} - {cfdi.NombreEmisor}";
                lblDetalleReceptor.Text = $"Receptor: {cfdi.RfcReceptor} - {cfdi.NombreReceptor}";
                lblDetalleTotales.Text = $"Subtotal: {cfdi.SubtotalMoneda:N2} | IVA: {cfdi.IvaMoneda:N2} | Total: {cfdi.TotalMoneda:N2} {cfdi.Moneda}";
                lblDetalleSaldo.Text = $"Saldo pendiente: {cfdi.SaldoPendienteMoneda:N2} | CFDI: {cfdi.EstatusCfdi} | SAT: {cfdi.EstatusSat}";

                DgvConceptos.DataSource = null;
                DgvConceptos.DataSource = _cfdiRepo.ObtenerConceptosPorCfdi(cfdi.IdCfdi).ToList();

                DgvImpuestos.DataSource = null;
                DgvImpuestos.DataSource = _cfdiRepo.ObtenerImpuestosPorCfdi(cfdi.IdCfdi).ToList();

                ConfigurarColumnasGrids();
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmCfdi.dgvCfdi_SelectionChanged", "No se pudo cargar el detalle del CFDI.");
            }
        }

        private void LimpiarDetalleCfdi()
        {
            lblDetalleUuid.Text = "UUID: -";
            lblDetalleEmisor.Text = "Emisor: -";
            lblDetalleReceptor.Text = "Receptor: -";
            lblDetalleTotales.Text = "Subtotal: 0.00 | IVA: 0.00 | Total: 0.00";
            lblDetalleSaldo.Text = "Saldo pendiente: 0.00 | CFDI: - | SAT: -";
            DgvConceptos.DataSource = null;
            DgvImpuestos.DataSource = null;
        }

        private static decimal ParseDecimal(string? valor, decimal defecto) =>
            decimal.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal res) ? res : defecto;

        private static decimal? ParseNullableDecimal(string? valor) =>
            decimal.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal res) ? res : null;

        private static DateTime ParseDateTime(string? valor, DateTime defecto) =>
            DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime res) ? res : defecto;

        private static DateTime? ParseNullableDateTime(string? valor) =>
            DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime res) ? res : null;

        private void MostrarError(Exception ex, string origen, string mensajeBase)
        {
            string rutaLog = ErrorLogger.Registrar(ex, origen, SesionActual.UsuarioActivo?.Correo);
            MessageBox.Show(
                $"{mensajeBase}\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog: {rutaLog}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        private void ConfigurarColumnasGrids()
        {
            DgvCfdi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            DgvConceptos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            DgvImpuestos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            if (DgvCfdi.Columns.Count > 0)
            {
                string[] visiblesCfdi =
                {
            "Uuid", "TipoComprobante", "RfcEmisor", "NombreEmisor",
            "RfcReceptor", "MetodoPago", "Moneda", "TotalMoneda",
            "TotalMxn", "SaldoPendienteMoneda", "EstatusCfdi",
            "EstatusSat", "FechaEmision"
        };

                foreach (DataGridViewColumn col in DgvCfdi.Columns)
                    col.Visible = visiblesCfdi.Contains(col.Name);

                SetHeader(DgvCfdi, "Uuid", "UUID");
                SetHeader(DgvCfdi, "TipoComprobante", "Tipo");
                SetHeader(DgvCfdi, "RfcEmisor", "RFC Emisor");
                SetHeader(DgvCfdi, "NombreEmisor", "Emisor");
                SetHeader(DgvCfdi, "RfcReceptor", "RFC Receptor");
                SetHeader(DgvCfdi, "MetodoPago", "Método");
                SetHeader(DgvCfdi, "Moneda", "Moneda");
                SetHeader(DgvCfdi, "TotalMoneda", "Total", "N2");
                SetHeader(DgvCfdi, "TotalMxn", "Total MXN", "N2");
                SetHeader(DgvCfdi, "SaldoPendienteMoneda", "Saldo", "N2");
                SetHeader(DgvCfdi, "EstatusCfdi", "Estatus CFDI");
                SetHeader(DgvCfdi, "EstatusSat", "Estatus SAT");
                SetHeader(DgvCfdi, "FechaEmision", "Fecha Emisión", "yyyy-MM-dd HH:mm");
            }

            if (DgvConceptos.Columns.Count > 0)
            {
                string[] visiblesConceptos =
                {
            "ClaveProductoServicio", "ClaveUnidad", "Descripcion",
            "Cantidad", "ValorUnitario", "Importe", "Descuento"
        };

                foreach (DataGridViewColumn col in DgvConceptos.Columns)
                    col.Visible = visiblesConceptos.Contains(col.Name);

                SetHeader(DgvConceptos, "ClaveProductoServicio", "Clave Prod/Serv");
                SetHeader(DgvConceptos, "ClaveUnidad", "Unidad");
                SetHeader(DgvConceptos, "Descripcion", "Descripción");
                SetHeader(DgvConceptos, "Cantidad", "Cantidad", "N2");
                SetHeader(DgvConceptos, "ValorUnitario", "Valor Unit.", "N2");
                SetHeader(DgvConceptos, "Importe", "Importe", "N2");
                SetHeader(DgvConceptos, "Descuento", "Descuento", "N2");
            }

            if (DgvImpuestos.Columns.Count > 0)
            {
                string[] visiblesImpuestos =
                {
            "TipoImpuesto", "Impuesto", "TipoFactor",
            "TasaCuota", "Base", "Importe"
        };

                foreach (DataGridViewColumn col in DgvImpuestos.Columns)
                    col.Visible = visiblesImpuestos.Contains(col.Name);

                SetHeader(DgvImpuestos, "TipoImpuesto", "Tipo");
                SetHeader(DgvImpuestos, "Impuesto", "Impuesto");
                SetHeader(DgvImpuestos, "TipoFactor", "Factor");
                SetHeader(DgvImpuestos, "TasaCuota", "Tasa/Cuota", "N6");
                SetHeader(DgvImpuestos, "Base", "Base", "N2");
                SetHeader(DgvImpuestos, "Importe", "Importe", "N2");
            }
            EstilizarTablas();
        }

        private static void SetHeader(DataGridView dgv, string colName, string titulo, string? formato = null)
        {
            if (!dgv.Columns.Contains(colName)) return;
            var col = dgv.Columns[colName]!;
            col.HeaderText = titulo;
            if (!string.IsNullOrWhiteSpace(formato))
                col.DefaultCellStyle.Format = formato;
        }
        private void EstilizarTablas()
        {
            DataGridView[] grids = { DgvCfdi, DgvConceptos, DgvImpuestos };

            foreach (var dgv in grids)
            {
                dgv.BackgroundColor = BackColor;
                dgv.BorderStyle = BorderStyle.FixedSingle;
                dgv.GridColor = Color.FromArgb(90, 90, 90);
                dgv.RowHeadersVisible = false;
                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (!col.Visible) continue;

                    string nombre = col.Name;
                    bool esNumerica = nombre is "TotalMoneda" or "TotalMxn" or "SaldoPendienteMoneda"
                        or "Cantidad" or "ValorUnitario" or "Importe" or "Descuento"
                        or "TasaCuota" or "Base";

                    col.DefaultCellStyle.Alignment = esNumerica
                        ? DataGridViewContentAlignment.MiddleRight
                        : DataGridViewContentAlignment.MiddleLeft;
                }
            }
        }
    }
}