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
using System.Text;
using System.Windows.Forms;

namespace ContaSecure
{
    public partial class FrmPagosCfdi : Form
    {
        private readonly ICfdiRepositorio _cfdiRepo;
        private readonly CalculadoraDiferenciaCambiaria _calculadora;

        private TextBox? _txtUuid;
        private TextBox? _txtRfc;
        private TextBox? _txtReceptorEmisor;
        private ComboBox? _cmbEstatusSaldo;

        private ComboBox? _cmbCfdiPago;
        private NumericUpDown? _nudParcialidad;
        private NumericUpDown? _nudSaldoAnterior;
        private NumericUpDown? _nudMontoPagar;
        private NumericUpDown? _nudTipoCambioPago;
        private NumericUpDown? _nudSaldoInsoluto;
        private NumericUpDown? _nudDiferenciaCambiaria;
        private DateTimePicker? _dtpFechaPago;

        private Label? _lblResumen;
        private TabControl? _tabControl;
        private DataGridView? _dgvDocumentos;
        private DataGridView? _dgvControlPagos;
        private DataGridView? _dgvHistorial;

        private ComprobanteFiscal? _documentoSeleccionado;
        private bool _actualizandoCalculo;

        private sealed class ItemCfdiPago
        {
            public int IdCfdi { get; init; }
            public string Descripcion { get; init; } = string.Empty;
            public decimal TipoCambio { get; init; }
            public override string ToString() => Descripcion;
        }

        public FrmPagosCfdi()
        {
            InitializeComponent();
            _cfdiRepo = new CfdiRepositorio();
            _calculadora = new CalculadoraDiferenciaCambiaria();

            Load -= FrmPagosCfdi_Load;
            Load += FrmPagosCfdi_Load;
        }

        private void FrmPagosCfdi_Load(object? sender, EventArgs e)
        {
            if (!SesionActual.HaySesionActiva || SesionActual.UsuarioActivo == null)
            {
                Close();
                return;
            }

            MapearControlesDesdeDiseno();
            ConfigurarControles();
            ConectarEventos();
            CargarTodo();
        }

        private void MapearControlesDesdeDiseno()
        {
            var todos = ObtenerTodosLosControles(this).ToList();

            _lblResumen = todos.OfType<Label>()
                .FirstOrDefault(l => Normalizar(l.Text).Contains("saldos") || Normalizar(l.Text).Contains("totales"));

            _txtUuid = BuscarControlDebajoDeLabel<TextBox>(todos, "uuid");
            _txtRfc = BuscarControlDebajoDeLabel<TextBox>(todos, "rfc");
            _txtReceptorEmisor = BuscarControlDebajoDeLabel<TextBox>(todos, "receptor");
            _cmbEstatusSaldo = BuscarControlDebajoDeLabel<ComboBox>(todos, "estatus");

            _cmbCfdiPago = BuscarControlDebajoDeLabel<ComboBox>(todos, "tipo de pago")
                           ?? todos.OfType<ComboBox>().FirstOrDefault(c => c != _cmbEstatusSaldo);

            _nudParcialidad = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "parcialidad");
            _nudSaldoAnterior = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "saldo anterior");
            _nudMontoPagar = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "monto a pagar");
            _nudTipoCambioPago = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "tipo de cambio");
            _nudSaldoInsoluto = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "saldo insoluto");
            _nudDiferenciaCambiaria = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "diferencia cambiaria");

            _dtpFechaPago = BuscarControlDebajoDeLabel<DateTimePicker>(todos, "fecha de pago")
                            ?? todos.OfType<DateTimePicker>().FirstOrDefault();

            _tabControl = todos.OfType<TabControl>().FirstOrDefault();
            if (_tabControl != null)
            {
                foreach (TabPage page in _tabControl.TabPages)
                {
                    var grid = ObtenerTodosLosControles(page).OfType<DataGridView>().FirstOrDefault();
                    if (grid == null) continue;

                    string titulo = Normalizar(page.Text);
                    if (titulo.Contains("documentos"))
                        _dgvDocumentos = grid;
                    else if (titulo.Contains("control"))
                        _dgvControlPagos = grid;
                    else if (titulo.Contains("historial"))
                        _dgvHistorial = grid;
                }

                var grids = todos.OfType<DataGridView>().ToList();
                _dgvDocumentos ??= grids.ElementAtOrDefault(0);
                _dgvControlPagos ??= grids.ElementAtOrDefault(1) ?? _dgvDocumentos;
                _dgvHistorial ??= grids.ElementAtOrDefault(2) ?? _dgvDocumentos;
            }
        }

        private void ConfigurarControles()
        {
            if (_cmbEstatusSaldo != null)
            {
                _cmbEstatusSaldo.DropDownStyle = ComboBoxStyle.DropDownList;
                _cmbEstatusSaldo.Items.Clear();
                _cmbEstatusSaldo.Items.AddRange(new object[]
                {
                    "CON SALDO (PPD)",
                    "TODOS VIGENTES",
                    "LIQUIDADOS (SALDO 0)",
                    "CANCELADOS"
                });
                _cmbEstatusSaldo.SelectedIndex = 0;
            }

            if (_cmbCfdiPago != null)
            {
                _cmbCfdiPago.DropDownStyle = ComboBoxStyle.DropDownList;
            }

            ConfigurarNumeric(_nudParcialidad, 0, 1, 9999, 1, soloLectura: false);
            ConfigurarNumeric(_nudSaldoAnterior, 2, 0m, 999999999m, 0m, soloLectura: true);
            ConfigurarNumeric(_nudMontoPagar, 2, 0m, 999999999m, 0m, soloLectura: false);
            ConfigurarNumeric(_nudTipoCambioPago, 6, 0.000001m, 999999m, 1.000000m, soloLectura: false);
            ConfigurarNumeric(_nudSaldoInsoluto, 2, 0m, 999999999m, 0m, soloLectura: true);
            ConfigurarNumeric(_nudDiferenciaCambiaria, 2, -999999999m, 999999999m, 0m, soloLectura: true);

            if (_dtpFechaPago != null)
                _dtpFechaPago.Value = DateTime.Now;

            ConfigurarGrid(_dgvDocumentos);
            ConfigurarGrid(_dgvControlPagos);
            ConfigurarGrid(_dgvHistorial);

            if (_tabControl != null)
            {
                _tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
        }

        private static void ConfigurarNumeric(
            NumericUpDown? nud,
            int decimales,
            decimal minimo,
            decimal maximo,
            decimal valorInicial,
            bool soloLectura)
        {
            if (nud == null) return;
            nud.DecimalPlaces = decimales;
            nud.Minimum = minimo;
            nud.Maximum = maximo;
            nud.Value = Math.Clamp(valorInicial, minimo, maximo);
            nud.ReadOnly = soloLectura;
            nud.ThousandsSeparator = true;
            if (soloLectura)
            {
                nud.InterceptArrowKeys = false;
                nud.BackColor = SystemColors.Control;
            }
        }

        private void ConfigurarGrid(DataGridView? dgv)
        {
            if (dgv == null) return;
            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = BackColor;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.GridColor = Color.FromArgb(90, 90, 90);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.DataError -= Grid_DataError;
            dgv.DataError += Grid_DataError;
        }

        private static void Grid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void ConectarEventos()
        {
            ConectarBoton("buscar", (_, _) => CargarDocumentosYControl());
            ConectarBoton("limpiar", (_, _) => LimpiarFiltros());
            ConectarBoton("refrescar", (_, _) => CargarTodo());
            ConectarBoton("aplicar pago", (_, _) => AplicarPago());
            ConectarBoton("volver", (_, _) => Close());

            if (_nudMontoPagar != null)
            {
                _nudMontoPagar.ValueChanged -= MontoOTipoCambio_ValueChanged;
                _nudMontoPagar.ValueChanged += MontoOTipoCambio_ValueChanged;
            }

            if (_nudTipoCambioPago != null)
            {
                _nudTipoCambioPago.ValueChanged -= MontoOTipoCambio_ValueChanged;
                _nudTipoCambioPago.ValueChanged += MontoOTipoCambio_ValueChanged;
            }

            if (_cmbCfdiPago != null)
            {
                _cmbCfdiPago.SelectedIndexChanged -= CmbCfdiPago_SelectedIndexChanged;
                _cmbCfdiPago.SelectedIndexChanged += CmbCfdiPago_SelectedIndexChanged;
            }

            if (_dgvDocumentos != null)
            {
                _dgvDocumentos.SelectionChanged -= DgvDocumentos_SelectionChanged;
                _dgvDocumentos.SelectionChanged += DgvDocumentos_SelectionChanged;
            }
        }

        private void ConectarBoton(string textoClave, EventHandler handler)
        {
            var btn = ObtenerTodosLosControles(this).OfType<Button>()
                .FirstOrDefault(b => Normalizar(b.Text).Contains(textoClave));

            if (btn != null)
            {
                btn.Click -= handler;
                btn.Click += handler;
            }
        }

        private void CargarTodo()
        {
            CargarComboCfdiPago();
            CargarDocumentosYControl();
        }

        private void CargarComboCfdiPago()
        {
            if (_cmbCfdiPago == null) return;

            try
            {
                var pagos = _cfdiRepo.ListarComprobantes(
                    tipoComprobante: "P",
                    estatusCfdi: "VIGENTE"
                ).ToList();

                _cmbCfdiPago.Items.Clear();

                if (pagos.Count == 0)
                {
                    _cmbCfdiPago.Items.Add("Sin CFDIs tipo P vigentes (importa uno en CFDI)");
                    _cmbCfdiPago.SelectedIndex = 0;
                    return;
                }

                foreach (var p in pagos)
                {
                    string cortoUuid = p.Uuid.Length > 13 ? p.Uuid[..13] + "..." : p.Uuid;
                    _cmbCfdiPago.Items.Add(new ItemCfdiPago
                    {
                        IdCfdi = p.IdCfdi,
                        TipoCambio = p.TipoCambio > 0 ? p.TipoCambio : 1.000000m,
                        Descripcion = $"{cortoUuid} | {p.RfcEmisor} | {p.FechaEmision:yyyy-MM-dd} | {p.Moneda}"
                    });
                }

                _cmbCfdiPago.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmPagosCfdi.CargarComboCfdiPago", "No se pudieron cargar los CFDIs de pago (tipo P).");
            }
        }

        private void CargarDocumentosYControl()
        {
            try
            {
                string uuidFiltro = _txtUuid?.Text.Trim() ?? string.Empty;
                string rfcFiltro = _txtRfc?.Text.Trim() ?? string.Empty;
                string partyFiltro = _txtReceptorEmisor?.Text.Trim() ?? string.Empty;
                string modoFiltro = _cmbEstatusSaldo?.SelectedItem?.ToString() ?? "CON SALDO (PPD)";

                string? estatusCfdi = modoFiltro == "CANCELADOS" ? "CANCELADO" : "VIGENTE";

                var todos = _cfdiRepo.ListarComprobantes(
                    busqueda: null,
                    tipoComprobante: null,
                    estatusCfdi: estatusCfdi,
                    estatusSat: null
                ).Where(c => c.TipoComprobante != "P").ToList();

                IEnumerable<ComprobanteFiscal> filtrados = todos;

                if (!string.IsNullOrWhiteSpace(uuidFiltro))
                    filtrados = filtrados.Where(c => c.Uuid.Contains(uuidFiltro, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(rfcFiltro))
                    filtrados = filtrados.Where(c =>
                        c.RfcEmisor.Contains(rfcFiltro, StringComparison.OrdinalIgnoreCase) ||
                        c.RfcReceptor.Contains(rfcFiltro, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(partyFiltro))
                    filtrados = filtrados.Where(c =>
                        (c.NombreEmisor?.Contains(partyFiltro, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (c.NombreReceptor?.Contains(partyFiltro, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        c.RfcEmisor.Contains(partyFiltro, StringComparison.OrdinalIgnoreCase) ||
                        c.RfcReceptor.Contains(partyFiltro, StringComparison.OrdinalIgnoreCase));

                filtrados = modoFiltro switch
                {
                    "CON SALDO (PPD)" => filtrados.Where(c => c.SaldoPendienteMoneda > 0m),
                    "LIQUIDADOS (SALDO 0)" => filtrados.Where(c => c.SaldoPendienteMoneda == 0m),
                    _ => filtrados
                };

                var listaDocs = filtrados.ToList();

                if (_dgvDocumentos != null)
                {
                    _dgvDocumentos.DataSource = null;
                    _dgvDocumentos.DataSource = listaDocs;
                    FormatearGridDocumentos(_dgvDocumentos);
                }

                if (_dgvControlPagos != null)
                {
                    string busquedaVista = !string.IsNullOrWhiteSpace(uuidFiltro) ? uuidFiltro
                        : !string.IsNullOrWhiteSpace(rfcFiltro) ? rfcFiltro
                        : partyFiltro;

                    DataTable dtControl = _cfdiRepo.ListarControlCfdiPagos(busquedaVista);
                    _dgvControlPagos.DataSource = null;
                    _dgvControlPagos.DataSource = dtControl;
                    FormatearGridGenerico(_dgvControlPagos);
                }

                decimal totalFacturadoMxn = listaDocs.Sum(x => x.TotalMxn);
                decimal saldoPendiente = listaDocs.Sum(x => x.SaldoPendienteMoneda);
                if (_lblResumen != null)
                {
                    _lblResumen.Text = $"Docs: {listaDocs.Count} | Total MXN: {totalFacturadoMxn:N2} | Saldo Pendiente: {saldoPendiente:N2}";
                }

                if (listaDocs.Count == 0)
                {
                    LimpiarCapturaPago();
                    CargarHistorial(null);
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmPagosCfdi.CargarDocumentosYControl", "No se pudieron cargar los documentos CFDI.");
            }
        }

        private void DgvDocumentos_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dgvDocumentos?.CurrentRow?.DataBoundItem is not ComprobanteFiscal doc)
            {
                _documentoSeleccionado = null;
                LimpiarCapturaPago();
                return;
            }

            _documentoSeleccionado = doc;

            try
            {
                var historialDoc = _cfdiRepo.ObtenerAplicacionesPago(doc.IdCfdi).ToList();
                int siguienteParcialidad = historialDoc.Count == 0
                    ? 1
                    : historialDoc.Max(x => x.NumeroParcialidad) + 1;

                _actualizandoCalculo = true;

                if (_nudParcialidad != null)
                    _nudParcialidad.Value = Math.Clamp(siguienteParcialidad, _nudParcialidad.Minimum, _nudParcialidad.Maximum);

                if (_nudSaldoAnterior != null)
                    _nudSaldoAnterior.Value = Math.Clamp(doc.SaldoPendienteMoneda, _nudSaldoAnterior.Minimum, _nudSaldoAnterior.Maximum);

                if (_nudMontoPagar != null)
                    _nudMontoPagar.Value = Math.Clamp(doc.SaldoPendienteMoneda, _nudMontoPagar.Minimum, _nudMontoPagar.Maximum);

                if (_nudTipoCambioPago != null)
                {
                    decimal tcSugerido = doc.Moneda == "MXN"
                        ? 1.000000m
                        : (_cmbCfdiPago?.SelectedItem is ItemCfdiPago pagoItem && pagoItem.TipoCambio > 0
                            ? pagoItem.TipoCambio
                            : (doc.TipoCambio > 0 ? doc.TipoCambio : 1.000000m));

                    _nudTipoCambioPago.Value = Math.Clamp(tcSugerido, _nudTipoCambioPago.Minimum, _nudTipoCambioPago.Maximum);
                }

                _actualizandoCalculo = false;
                RecalcularMontosPago();
                CargarHistorial(doc.IdCfdi);
            }
            catch (Exception ex)
            {
                _actualizandoCalculo = false;
                MostrarError(ex, "FrmPagosCfdi.DgvDocumentos_SelectionChanged", "No se pudo cargar el detalle del documento.");
            }
        }

        private void CmbCfdiPago_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_documentoSeleccionado != null &&
                _documentoSeleccionado.Moneda != "MXN" &&
                _cmbCfdiPago?.SelectedItem is ItemCfdiPago itemPago &&
                itemPago.TipoCambio > 0 &&
                _nudTipoCambioPago != null)
            {
                _nudTipoCambioPago.Value = Math.Clamp(itemPago.TipoCambio, _nudTipoCambioPago.Minimum, _nudTipoCambioPago.Maximum);
            }
        }

        private void MontoOTipoCambio_ValueChanged(object? sender, EventArgs e)
        {
            if (_actualizandoCalculo) return;
            RecalcularMontosPago();
        }

        private void RecalcularMontosPago()
        {
            if (_nudSaldoAnterior == null || _nudMontoPagar == null ||
                _nudTipoCambioPago == null || _nudSaldoInsoluto == null || _nudDiferenciaCambiaria == null)
                return;

            decimal saldoAnterior = _nudSaldoAnterior.Value;
            decimal montoPagar = _nudMontoPagar.Value;
            decimal tcPago = _nudTipoCambioPago.Value <= 0 ? 1.000000m : _nudTipoCambioPago.Value;
            decimal tcOrigen = (_documentoSeleccionado?.TipoCambio ?? 1.000000m) <= 0
                ? 1.000000m
                : _documentoSeleccionado!.TipoCambio;

            if (montoPagar > saldoAnterior)
            {
                _nudSaldoInsoluto.Value = 0m;
                _nudDiferenciaCambiaria.Value = 0m;
                return;
            }

            if (montoPagar == 0m)
            {
                _nudSaldoInsoluto.Value = Math.Clamp(saldoAnterior, _nudSaldoInsoluto.Minimum, _nudSaldoInsoluto.Maximum);
                _nudDiferenciaCambiaria.Value = 0m;
                return;
            }

            var resultado = _calculadora.CalcularDetallePago(
                saldoAnteriorMoneda: saldoAnterior,
                montoPagadoMoneda: montoPagar,
                tipoCambioOrigen: tcOrigen,
                tipoCambioPago: tcPago
            );

            _nudSaldoInsoluto.Value = Math.Clamp(resultado.SaldoInsolutoMoneda, _nudSaldoInsoluto.Minimum, _nudSaldoInsoluto.Maximum);
            _nudDiferenciaCambiaria.Value = Math.Clamp(resultado.DiferenciaCambiariaMxn, _nudDiferenciaCambiaria.Minimum, _nudDiferenciaCambiaria.Maximum);
        }

        private void AplicarPago()
        {
            try
            {
                if (_documentoSeleccionado == null)
                {
                    MessageBox.Show("Selecciona un CFDI documento de la tabla primero.", "Sin documento",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_cmbCfdiPago?.SelectedItem is not ItemCfdiPago cfdiPagoSeleccionado)
                {
                    MessageBox.Show(
                        "Debes seleccionar un CFDI de Pago (tipo P) vigente.\nSi aún no tienes ninguno, impórtalo primero en Gestión de CFDI.",
                        "CFDI de Pago requerido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (cfdiPagoSeleccionado.IdCfdi == _documentoSeleccionado.IdCfdi)
                {
                    MessageBox.Show("El CFDI de pago y el CFDI documento no pueden ser el mismo comprobante.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_documentoSeleccionado.EstatusCfdi != "VIGENTE")
                {
                    MessageBox.Show("No se pueden aplicar pagos a un comprobante CANCELADO.",
                        "Documento cancelado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal saldoAnterior = _documentoSeleccionado.SaldoPendienteMoneda;
                if (saldoAnterior <= 0m)
                {
                    MessageBox.Show("Este documento ya no tiene saldo pendiente por pagar.",
                        "Sin saldo pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal montoPagar = _nudMontoPagar?.Value ?? 0m;
                int parcialidad = (int)(_nudParcialidad?.Value ?? 1);
                decimal tcPago = _nudTipoCambioPago?.Value ?? 1.000000m;
                DateTime fechaPago = _dtpFechaPago?.Value ?? DateTime.Now;

                decimal tcOrigen = _documentoSeleccionado.TipoCambio <= 0 ? 1.000000m : _documentoSeleccionado.TipoCambio;
                var calculo = _calculadora.CalcularDetallePago(saldoAnterior, montoPagar, tcOrigen, tcPago);

                var confirmar = MessageBox.Show(
                    $"¿Confirmas aplicar la parcialidad #{parcialidad}?\n\n" +
                    $"Documento: {_documentoSeleccionado.Uuid}\n" +
                    $"Saldo anterior: {calculo.SaldoAnteriorMoneda:N2} {_documentoSeleccionado.Moneda}\n" +
                    $"Monto pagado: {calculo.MontoPagadoMoneda:N2} {_documentoSeleccionado.Moneda}\n" +
                    $"Saldo insoluto: {calculo.SaldoInsolutoMoneda:N2} {_documentoSeleccionado.Moneda}\n" +
                    $"Monto MXN: {calculo.MontoPagadoMxn:N2}\n" +
                    $"Dif. cambiaria MXN: {calculo.DiferenciaCambiariaMxn:N2}",
                    "Confirmar aplicación de pago",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmar != DialogResult.Yes)
                    return;

                _cfdiRepo.RegistrarPagoCfdi(
                    idPago: cfdiPagoSeleccionado.IdCfdi,
                    idDocumento: _documentoSeleccionado.IdCfdi,
                    parcialidad: parcialidad,
                    monto: calculo.MontoPagadoMoneda,
                    tipoCambio: tcPago,
                    montoMxn: calculo.MontoPagadoMxn,
                    diferenciaCambiariaMxn: calculo.DiferenciaCambiariaMxn,
                    fechaPago: fechaPago
                );

                MessageBox.Show("Pago aplicado correctamente y saldo actualizado.", "Pago registrado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idDocActual = _documentoSeleccionado.IdCfdi;
                CargarDocumentosYControl();
                CargarHistorial(idDocActual);
            }
            catch (ArgumentException exVal)
            {
                MessageBox.Show(exVal.Message, "Datos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmPagosCfdi.AplicarPago", "No se pudo aplicar el pago al CFDI.");
            }
        }

        private void CargarHistorial(int? idCfdiDocumento)
        {
            if (_dgvHistorial == null) return;

            try
            {
                var historial = _cfdiRepo.ObtenerAplicacionesPago(idCfdiDocumento).ToList();
                _dgvHistorial.DataSource = null;
                _dgvHistorial.DataSource = historial;
                FormatearGridHistorial(_dgvHistorial);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmPagosCfdi.CargarHistorial", "No se pudo cargar el historial de parcialidades.");
            }
        }

        private void LimpiarFiltros()
        {
            _txtUuid?.Clear();
            _txtRfc?.Clear();
            _txtReceptorEmisor?.Clear();
            if (_cmbEstatusSaldo != null && _cmbEstatusSaldo.Items.Count > 0)
                _cmbEstatusSaldo.SelectedIndex = 0;

            CargarDocumentosYControl();
        }

        private void LimpiarCapturaPago()
        {
            _actualizandoCalculo = true;
            if (_nudParcialidad != null) _nudParcialidad.Value = 1;
            if (_nudSaldoAnterior != null) _nudSaldoAnterior.Value = 0m;
            if (_nudMontoPagar != null) _nudMontoPagar.Value = 0m;
            if (_nudTipoCambioPago != null) _nudTipoCambioPago.Value = 1.000000m;
            if (_nudSaldoInsoluto != null) _nudSaldoInsoluto.Value = 0m;
            if (_nudDiferenciaCambiaria != null) _nudDiferenciaCambiaria.Value = 0m;
            _actualizandoCalculo = false;
        }

        private static void FormatearGridDocumentos(DataGridView dgv)
        {
            if (dgv.Columns.Contains("XmlArchivo"))
                dgv.Columns.Remove("XmlArchivo");

            string[] visibles =
            {
                "Uuid", "TipoComprobante", "MetodoPago", "RfcEmisor", "NombreEmisor",
                "RfcReceptor", "Moneda", "TipoCambio", "TotalMoneda", "TotalMxn",
                "SaldoPendienteMoneda", "EstatusCfdi", "EstatusSat", "FechaEmision"
            };

            foreach (DataGridViewColumn col in dgv.Columns)
                col.Visible = visibles.Contains(col.Name);

            SetCol(dgv, "Uuid", "UUID");
            SetCol(dgv, "TipoComprobante", "Tipo");
            SetCol(dgv, "MetodoPago", "Método");
            SetCol(dgv, "RfcEmisor", "RFC Emisor");
            SetCol(dgv, "NombreEmisor", "Emisor");
            SetCol(dgv, "RfcReceptor", "RFC Receptor");
            SetCol(dgv, "Moneda", "Moneda");
            SetCol(dgv, "TipoCambio", "T.C.", "N6", true);
            SetCol(dgv, "TotalMoneda", "Total", "N2", true);
            SetCol(dgv, "TotalMxn", "Total MXN", "N2", true);
            SetCol(dgv, "SaldoPendienteMoneda", "Saldo Pendiente", "N2", true);
            SetCol(dgv, "EstatusCfdi", "Estatus CFDI");
            SetCol(dgv, "EstatusSat", "Estatus SAT");
            SetCol(dgv, "FechaEmision", "Fecha Emisión", "yyyy-MM-dd HH:mm");
        }

        private static void FormatearGridHistorial(DataGridView dgv)
        {
            SetCol(dgv, "IdAplicacion", "ID");
            SetCol(dgv, "IdCfdiPago", "ID CFDI Pago");
            SetCol(dgv, "IdCfdiDocumento", "ID Documento");
            SetCol(dgv, "NumeroParcialidad", "Parcialidad");
            SetCol(dgv, "SalarioAnteriorMoneda", "Saldo Anterior", "N2", true);
            SetCol(dgv, "MontoPagadoMoneda", "Monto Pagado", "N2", true);
            SetCol(dgv, "SaldoInsolutoMoneda", "Saldo Insoluto", "N2", true);
            SetCol(dgv, "TipoCambioPago", "T.C. Pago", "N6", true);
            SetCol(dgv, "MontoPagadoMxn", "Pagado MXN", "N2", true);
            SetCol(dgv, "DiferenciaCambiariaMxn", "Dif. Cambiaria MXN", "N2", true);
            SetCol(dgv, "FechaPago", "Fecha Pago", "yyyy-MM-dd HH:mm");
        }

        private static void FormatearGridGenerico(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.ValueType == typeof(decimal) || col.ValueType == typeof(double))
                {
                    col.DefaultCellStyle.Format = "N2";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private static void SetCol(DataGridView dgv, string name, string header, string? format = null, bool derecha = false)
        {
            if (!dgv.Columns.Contains(name)) return;
            var col = dgv.Columns[name]!;
            col.HeaderText = header;
            if (!string.IsNullOrWhiteSpace(format))
                col.DefaultCellStyle.Format = format;
            col.DefaultCellStyle.Alignment = derecha
                ? DataGridViewContentAlignment.MiddleRight
                : DataGridViewContentAlignment.MiddleLeft;
        }

        private static T? BuscarControlDebajoDeLabel<T>(List<Control> controles, string textoLabel) where T : Control
        {
            var label = controles.OfType<Label>()
                .FirstOrDefault(l => Normalizar(l.Text).Contains(textoLabel));

            if (label == null) return null;

            return controles.OfType<T>()
                .Where(c => c.Parent == label.Parent && c.Top >= label.Top - 5 && c.Top <= label.Bottom + 45)
                .OrderBy(c => Math.Abs(c.Left - label.Left))
                .FirstOrDefault();
        }

        private static IEnumerable<Control> ObtenerTodosLosControles(Control raiz)
        {
            foreach (Control c in raiz.Controls)
            {
                yield return c;
                foreach (Control hijo in ObtenerTodosLosControles(c))
                    yield return hijo;
            }
        }

        private static string Normalizar(string? texto) =>
            (texto ?? string.Empty).Trim().ToLowerInvariant();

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
    }
}
