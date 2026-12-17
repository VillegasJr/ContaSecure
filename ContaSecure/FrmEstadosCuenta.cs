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
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace ContaSecure
{
    public partial class FrmEstadosCuenta : Form
    {
        private readonly IConciliacionRepositorio _conciliacionRepo;

        private ComboBox? _cmbCuentaBancaria;
        private Label? _lblBanco;
        private Label? _lblNumeroCuenta;
        private Label? _lblClabe;
        private Label? _lblMoneda;

        private DateTimePicker? _dtpFechaInicio;
        private DateTimePicker? _dtpFechaFin;
        private NumericUpDown? _nudSaldoInicial;
        private NumericUpDown? _nudSaldoFinal;

        private DateTimePicker? _dtpFechaOperacion;
        private DateTimePicker? _dtpFechaValor;
        private ComboBox? _cmbTipoMovimiento;
        private TextBox? _txtReferencia;
        private TextBox? _txtDescripcion;
        private NumericUpDown? _nudImporte;
        private NumericUpDown? _nudSaldoBancario;

        private TabControl? _tabControl;
        private DataGridView? _dgvEstadosCuenta;
        private DataGridView? _dgvMovimientos;

        private CuentaBancaria? _cuentaSeleccionada;
        private EstadoCuenta? _estadoSeleccionado;

        private sealed class ItemCuentaBancaria
        {
            public CuentaBancaria Cuenta { get; init; } = null!;
            public override string ToString() =>
                $"{Cuenta.Banco} - {Cuenta.NombreCuenta} ({Cuenta.NumeroCuenta}) [{Cuenta.Moneda}]";
        }

        public FrmEstadosCuenta()
        {
            InitializeComponent();
            _conciliacionRepo = new ConcilacionRepositorio();

            Load -= FrmEstadosCuenta_Load;
            Load += FrmEstadosCuenta_Load;
        }

        private void FrmEstadosCuenta_Load(object? sender, EventArgs e)
        {
            if (!SesionActual.HaySesionActiva || SesionActual.UsuarioActivo == null)
            {
                Close();
                return;
            }

            MapearControlesDesdeDiseno();
            ConfigurarControles();
            ConectarEventos();
            CargarCuentasBancarias();
        }

        private void MapearControlesDesdeDiseno()
        {
            var todos = ObtenerTodosLosControles(this).ToList();

            _cmbCuentaBancaria = BuscarControlDebajoDeLabel<ComboBox>(todos, "cuenta bancaria")
                                 ?? todos.OfType<ComboBox>().FirstOrDefault(c => !Normalizar(c.Name).Contains("tipo"));

            _lblBanco = BuscarEtiquetaValor(todos, "banco");
            _lblNumeroCuenta = BuscarEtiquetaValor(todos, "numero de cuenta") ?? BuscarEtiquetaValor(todos, "número de cuenta");
            _lblClabe = BuscarEtiquetaValor(todos, "clabe");
            _lblMoneda = BuscarEtiquetaValor(todos, "moneda");

            _dtpFechaInicio = BuscarControlDebajoDeLabel<DateTimePicker>(todos, "fecha inicio");
            _dtpFechaFin = BuscarControlDebajoDeLabel<DateTimePicker>(todos, "fecha fin");
            _nudSaldoInicial = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "saldo inicial");
            _nudSaldoFinal = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "saldo final");

            _dtpFechaOperacion = BuscarControlDebajoDeLabel<DateTimePicker>(todos, "fecha operacion")
                                 ?? BuscarControlDebajoDeLabel<DateTimePicker>(todos, "fecha operación");
            _dtpFechaValor = BuscarControlDebajoDeLabel<DateTimePicker>(todos, "fecha valor");

            _cmbTipoMovimiento = BuscarControlDebajoDeLabel<ComboBox>(todos, "tipo de movimiento")
                                 ?? todos.OfType<ComboBox>().FirstOrDefault(c => c != _cmbCuentaBancaria);

            _txtReferencia = BuscarControlDebajoDeLabel<TextBox>(todos, "referencia");
            _txtDescripcion = BuscarControlDebajoDeLabel<TextBox>(todos, "descripcion")
                              ?? BuscarControlDebajoDeLabel<TextBox>(todos, "descripción");
            _nudImporte = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "importe");
            _nudSaldoBancario = BuscarControlDebajoDeLabel<NumericUpDown>(todos, "saldo bancario");

            _tabControl = todos.OfType<TabControl>().FirstOrDefault();
            if (_tabControl != null)
            {
                foreach (TabPage page in _tabControl.TabPages)
                {
                    var grid = ObtenerTodosLosControles(page).OfType<DataGridView>().FirstOrDefault();
                    if (grid == null) continue;

                    string titulo = Normalizar(page.Text);
                    if (titulo.Contains("movimientos"))
                        _dgvMovimientos = grid;
                    else if (titulo.Contains("estados"))
                        _dgvEstadosCuenta = grid;
                }

                var grids = todos.OfType<DataGridView>().ToList();
                _dgvEstadosCuenta ??= grids.ElementAtOrDefault(0);
                _dgvMovimientos ??= grids.ElementAtOrDefault(1) ?? _dgvEstadosCuenta;
            }
        }

        private void ConfigurarControles()
        {
            if (_cmbCuentaBancaria != null)
                _cmbCuentaBancaria.DropDownStyle = ComboBoxStyle.DropDownList;

            if (_cmbTipoMovimiento != null)
            {
                _cmbTipoMovimiento.DropDownStyle = ComboBoxStyle.DropDownList;
                _cmbTipoMovimiento.Items.Clear();
                _cmbTipoMovimiento.Items.AddRange(new object[] { "ABONO", "CARGO" });
                _cmbTipoMovimiento.SelectedIndex = 0;
            }

            DateTime hoy = DateTime.Today;
            if (_dtpFechaInicio != null) _dtpFechaInicio.Value = new DateTime(hoy.Year, hoy.Month, 1);
            if (_dtpFechaFin != null) _dtpFechaFin.Value = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(1).AddDays(-1);
            if (_dtpFechaOperacion != null) _dtpFechaOperacion.Value = DateTime.Now;
            if (_dtpFechaValor != null) _dtpFechaValor.Value = DateTime.Now;

            ConfigurarNumeric(_nudSaldoInicial, -999999999m, 999999999m, 0m);
            ConfigurarNumeric(_nudSaldoFinal, -999999999m, 999999999m, 0m);
            ConfigurarNumeric(_nudImporte, 0m, 999999999m, 0m);
            ConfigurarNumeric(_nudSaldoBancario, -999999999m, 999999999m, 0m);

            ConfigurarGrid(_dgvEstadosCuenta);
            ConfigurarGrid(_dgvMovimientos);

            if (_tabControl != null)
                _tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private static void ConfigurarNumeric(NumericUpDown? nud, decimal minimo, decimal maximo, decimal valorInicial)
        {
            if (nud == null) return;
            nud.DecimalPlaces = 2;
            nud.Minimum = minimo;
            nud.Maximum = maximo;
            nud.Value = Math.Clamp(valorInicial, minimo, maximo);
            nud.ThousandsSeparator = true;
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
            ConectarBoton("refrescar", (_, _) => CargarCuentasBancarias());
            ConectarBoton("importar estado de cuenta", (_, _) => ImportarEstadoCuentaDesdeArchivo());
            ConectarBoton("guardar estado de cuenta", (_, _) => GuardarEstadoCuentaManual());
            ConectarBoton("agregar movimiento", (_, _) => AgregarMovimientoManual());
            ConectarBoton("volver", (_, _) => Close());

            if (_cmbCuentaBancaria != null)
            {
                _cmbCuentaBancaria.SelectedIndexChanged -= CmbCuentaBancaria_SelectedIndexChanged;
                _cmbCuentaBancaria.SelectedIndexChanged += CmbCuentaBancaria_SelectedIndexChanged;
            }

            if (_dgvEstadosCuenta != null)
            {
                _dgvEstadosCuenta.SelectionChanged -= DgvEstadosCuenta_SelectionChanged;
                _dgvEstadosCuenta.SelectionChanged += DgvEstadosCuenta_SelectionChanged;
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

        private void CargarCuentasBancarias()
        {
            if (_cmbCuentaBancaria == null) return;

            try
            {
                var cuentas = _conciliacionRepo.ListarCuentasBancarias(soloActivas: true).ToList();
                _cmbCuentaBancaria.Items.Clear();

                if (cuentas.Count == 0)
                {
                    _cmbCuentaBancaria.Items.Add("Sin cuentas bancarias activas (agrega una en Catálogos)");
                    _cmbCuentaBancaria.SelectedIndex = 0;
                    _cuentaSeleccionada = null;
                    LimpiarDatosCuenta();
                    LimpiarGrids();
                    return;
                }

                foreach (var cta in cuentas)
                {
                    _cmbCuentaBancaria.Items.Add(new ItemCuentaBancaria { Cuenta = cta });
                }

                _cmbCuentaBancaria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmEstadosCuenta.CargarCuentasBancarias", "No se pudieron cargar las cuentas bancarias.");
            }
        }

        private void CmbCuentaBancaria_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cmbCuentaBancaria?.SelectedItem is not ItemCuentaBancaria item)
            {
                _cuentaSeleccionada = null;
                LimpiarDatosCuenta();
                return;
            }

            _cuentaSeleccionada = item.Cuenta;
            MostrarDatosCuenta(_cuentaSeleccionada);
            CargarEstadosYMovimientos(_cuentaSeleccionada.IdCuentaBancaria);
        }

        private void MostrarDatosCuenta(CuentaBancaria cuenta)
        {
            if (_lblBanco != null) _lblBanco.Text = $"Banco: {cuenta.Banco}";
            if (_lblNumeroCuenta != null) _lblNumeroCuenta.Text = $"Número de Cuenta: {cuenta.NumeroCuenta}";
            if (_lblClabe != null) _lblClabe.Text = $"CLABE: {(string.IsNullOrWhiteSpace(cuenta.Clave) ? "—" : cuenta.Clave)}";
            if (_lblMoneda != null) _lblMoneda.Text = $"Moneda: {cuenta.Moneda}";
        }

        private void LimpiarDatosCuenta()
        {
            if (_lblBanco != null) _lblBanco.Text = "Banco:";
            if (_lblNumeroCuenta != null) _lblNumeroCuenta.Text = "Número de Cuenta:";
            if (_lblClabe != null) _lblClabe.Text = "CLABE:";
            if (_lblMoneda != null) _lblMoneda.Text = "Moneda:";
        }

        private void CargarEstadosYMovimientos(int idCuentaBancaria)
        {
            try
            {
                var estados = _conciliacionRepo.ListarEstadosCuenta(idCuentaBancaria).ToList();
                _estadoSeleccionado = estados.FirstOrDefault();

                if (_dgvEstadosCuenta != null)
                {
                    _dgvEstadosCuenta.DataSource = null;
                    _dgvEstadosCuenta.DataSource = estados;
                    FormatearGridEstados(_dgvEstadosCuenta);
                }

                var movimientos = _conciliacionRepo.ListarMovimientos(idCuentaBancaria, _estadoSeleccionado?.IdEstadoCuenta).ToList();

                if (_dgvMovimientos != null)
                {
                    _dgvMovimientos.DataSource = null;
                    _dgvMovimientos.DataSource = movimientos;
                    FormatearGridMovimientos(_dgvMovimientos);
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmEstadosCuenta.CargarEstadosYMovimientos", "No se pudieron cargar los estados de cuenta y movimientos.");
            }
        }

        private void DgvEstadosCuenta_SelectionChanged(object? sender, EventArgs e)
        {
            if (_cuentaSeleccionada == null) return;
            if (_dgvEstadosCuenta?.CurrentRow?.DataBoundItem is not EstadoCuenta estado) return;

            _estadoSeleccionado = estado;

            try
            {
                var movimientos = _conciliacionRepo.ListarMovimientos(_cuentaSeleccionada.IdCuentaBancaria, estado.IdEstadoCuenta).ToList();
                if (_dgvMovimientos != null)
                {
                    _dgvMovimientos.DataSource = null;
                    _dgvMovimientos.DataSource = movimientos;
                    FormatearGridMovimientos(_dgvMovimientos);
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmEstadosCuenta.DgvEstadosCuenta_SelectionChanged", "No se pudieron filtrar los movimientos del estado de cuenta.");
            }
        }

        private void GuardarEstadoCuentaManual()
        {
            if (_cuentaSeleccionada == null)
            {
                MessageBox.Show("Selecciona una cuenta bancaria primero.", "Sin cuenta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateOnly fInicio = DateOnly.FromDateTime(_dtpFechaInicio?.Value.Date ?? DateTime.Today);
            DateOnly fFin = DateOnly.FromDateTime(_dtpFechaFin?.Value.Date ?? DateTime.Today);

            if (fFin < fInicio)
            {
                MessageBox.Show("La fecha fin no puede ser menor que la fecha inicio.", "Fechas inválidas",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal saldoIni = _nudSaldoInicial?.Value ?? 0m;
                decimal saldoFin = _nudSaldoFinal?.Value ?? 0m;
                string huella = CalcularSha256($"MANUAL|{_cuentaSeleccionada.IdCuentaBancaria}|{fInicio:yyyyMMdd}|{fFin:yyyyMMdd}|{saldoIni:F2}|{saldoFin:F2}|{Guid.NewGuid()}");

                var estado = new EstadoCuenta
                {
                    IdCuentaBancaria = _cuentaSeleccionada.IdCuentaBancaria,
                    FechaInicio = fInicio,
                    FechaFin = fFin,
                    SaldoInicial = saldoIni,
                    SaldoFinal = saldoFin,
                    ArchivoOriginal = "CAPTURA_MANUAL",
                    HashArchivo = huella,
                    Estatus = "IMPORTADO"
                };

                int idNuevo = _conciliacionRepo.ImportarEstadoCuenta(estado, Array.Empty<MovimientoBancario>());
                MessageBox.Show($"Estado de cuenta guardado correctamente (ID: {idNuevo}).", "Guardado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarEstadosYMovimientos(_cuentaSeleccionada.IdCuentaBancaria);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmEstadosCuenta.GuardarEstadoCuentaManual", "No se pudo guardar el estado de cuenta.");
            }
        }

        private void AgregarMovimientoManual()
        {
            if (_cuentaSeleccionada == null)
            {
                MessageBox.Show("Selecciona una cuenta bancaria primero.", "Sin cuenta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal importe = _nudImporte?.Value ?? 0m;
            if (importe <= 0m)
            {
                MessageBox.Show("El importe del movimiento debe ser mayor a cero.", "Importe inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipoSeleccion = _cmbTipoMovimiento?.SelectedItem?.ToString() ?? "ABONO";
            string tipoMov = tipoSeleccion.Equals("CARGO", StringComparison.OrdinalIgnoreCase)
                ? "RETIRO"
                : "DEPOSITO";

            DateTime fechaOp = _dtpFechaOperacion?.Value ?? DateTime.Now;
            DateOnly fechaVal = DateOnly.FromDateTime(_dtpFechaValor?.Value.Date ?? fechaOp.Date);
            string? referencia = string.IsNullOrWhiteSpace(_txtReferencia?.Text) ? null : _txtReferencia!.Text.Trim();
            string? descripcion = string.IsNullOrWhiteSpace(_txtDescripcion?.Text) ? null : _txtDescripcion!.Text.Trim();
            decimal? saldoBan = _nudSaldoBancario?.Value;

            try
            {
                var mov = new MovimientoBancario
                {
                    IdEstadoCuenta = _estadoSeleccionado?.IdEstadoCuenta ?? 0,
                    FachaOperacion = fechaOp,
                    FechaValor = fechaVal,
                    Referencia = referencia,
                    Descripcion = descripcion,
                    TipoMovimiento = tipoMov,
                    Moneda = string.IsNullOrWhiteSpace(_cuentaSeleccionada.Moneda) ? "MXN" : _cuentaSeleccionada.Moneda,
                    Importe = importe,
                    SaldoBancario = saldoBan,
                    HashMovimiento = CalcularSha256($"{_cuentaSeleccionada.IdCuentaBancaria}|{fechaOp:yyyy-MM-dd HH:mm:ss}|{tipoMov}|{importe:F2}|{referencia}|{descripcion}|{Guid.NewGuid()}"),
                    EstatusConciliacion = "PENDIENTE"
                };

                long idMov = _conciliacionRepo.RegistrarMovimientoManual(
                    _cuentaSeleccionada.IdCuentaBancaria,
                    _estadoSeleccionado?.IdEstadoCuenta,
                    mov);

                MessageBox.Show($"Movimiento registrado correctamente (ID: {idMov}).", "Movimiento agregado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _txtReferencia?.Clear();
                _txtDescripcion?.Clear();
                if (_nudImporte != null) _nudImporte.Value = 0m;

                CargarEstadosYMovimientos(_cuentaSeleccionada.IdCuentaBancaria);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmEstadosCuenta.AgregarMovimientoManual", "No se pudo agregar el movimiento bancario.");
            }
        }

        private void ImportarEstadoCuentaDesdeArchivo()
        {
            if (_cuentaSeleccionada == null)
            {
                MessageBox.Show("Selecciona una cuenta bancaria primero.", "Sin cuenta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Seleccionar archivo de estado de cuenta (CSV / TXT)",
                Filter = "Archivos CSV o TXT (*.csv;*.txt)|*.csv;*.txt|Todos los archivos (*.*)|*.*"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                byte[] bytesArchivo = File.ReadAllBytes(ofd.FileName);
                string hashArchivo = CalcularSha256Bytes(bytesArchivo);
                string[] lineas = File.ReadAllLines(ofd.FileName, Encoding.UTF8)
                    .Where(l => !string.IsNullOrWhiteSpace(l))
                    .ToArray();

                if (lineas.Length == 0)
                {
                    MessageBox.Show("El archivo seleccionado está vacío.", "Archivo vacío",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<MovimientoBancario> movimientos = new List<MovimientoBancario>();
                DateTime? minFecha = null;
                DateTime? maxFecha = null;
                decimal? ultimoSaldo = null;

                string[] formatosFecha = { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "dd-MM-yyyy" };

                foreach (string linea in lineas)
                {
                    char separador = linea.Contains(';') && !linea.Contains(',') ? ';' : ',';
                    string[] partes = linea.Split(separador);
                    if (partes.Length < 4) continue;

                    string fechaStr = partes[0].Trim().Trim('"');
                    if (!DateTime.TryParseExact(fechaStr, formatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaOp) &&
                        !DateTime.TryParse(fechaStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaOp) &&
                        !DateTime.TryParse(fechaStr, new CultureInfo("es-MX"), DateTimeStyles.None, out fechaOp))
                    {
                        continue;
                    }

                    string tipoRaw = partes[1].Trim().Trim('"').ToUpperInvariant();
                    bool esRetiro = tipoRaw.Contains("CARG") || tipoRaw.Contains("RETIR") ||
                                    tipoRaw == "D" || tipoRaw == "DEBITO" || tipoRaw == "DÉBITO";
                    string tipoMov = esRetiro ? "RETIRO" : "DEPOSITO";

                    string importeStr = partes[2].Trim().Trim('"').Replace("$", "").Replace(" ", "");
                    if (!decimal.TryParse(importeStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal importe) &&
                        !decimal.TryParse(importeStr, NumberStyles.Any, new CultureInfo("es-MX"), out importe))
                    {
                        continue;
                    }

                    importe = Math.Abs(importe);
                    if (importe <= 0m) continue;

                    string desc = partes[3].Trim().Trim('"');
                    string? refBanco = partes.Length > 4 && !string.IsNullOrWhiteSpace(partes[4])
                        ? partes[4].Trim().Trim('"')
                        : null;

                    decimal? saldoFila = null;
                    if (partes.Length > 5 && !string.IsNullOrWhiteSpace(partes[5]))
                    {
                        string saldoStr = partes[5].Trim().Trim('"').Replace("$", "").Replace(" ", "");
                        if (decimal.TryParse(saldoStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal sParsed) ||
                            decimal.TryParse(saldoStr, NumberStyles.Any, new CultureInfo("es-MX"), out sParsed))
                        {
                            saldoFila = sParsed;
                            ultimoSaldo = sParsed;
                        }
                    }

                    if (!minFecha.HasValue || fechaOp < minFecha.Value) minFecha = fechaOp;
                    if (!maxFecha.HasValue || fechaOp > maxFecha.Value) maxFecha = fechaOp;

                    movimientos.Add(new MovimientoBancario
                    {
                        FachaOperacion = fechaOp,
                        FechaValor = DateOnly.FromDateTime(fechaOp.Date),
                        Referencia = refBanco,
                        Descripcion = desc,
                        TipoMovimiento = tipoMov,
                        Moneda = string.IsNullOrWhiteSpace(_cuentaSeleccionada.Moneda) ? "MXN" : _cuentaSeleccionada.Moneda,
                        Importe = importe,
                        SaldoBancario = saldoFila,
                        HashMovimiento = CalcularSha256($"{hashArchivo}|{movimientos.Count}|{fechaOp:yyyy-MM-dd}|{tipoMov}|{importe:F2}|{desc}|{refBanco}"),
                        EstatusConciliacion = "PENDIENTE"
                    });
                }

                if (movimientos.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron filas válidas en el archivo.\nFormato esperado por línea: Fecha,TIPO(ABONO/CARGO),Importe,Descripcion[,Referencia,Saldo]",
                        "Formato no reconocido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DateOnly fIni = DateOnly.FromDateTime((minFecha ?? _dtpFechaInicio?.Value ?? DateTime.Today).Date);
                DateOnly fFin = DateOnly.FromDateTime((maxFecha ?? _dtpFechaFin?.Value ?? DateTime.Today).Date);
                decimal saldoIni = _nudSaldoInicial?.Value ?? 0m;
                decimal saldoFin = ultimoSaldo ?? (_nudSaldoFinal?.Value ?? 0m);

                var estado = new EstadoCuenta
                {
                    IdCuentaBancaria = _cuentaSeleccionada.IdCuentaBancaria,
                    FechaInicio = fIni,
                    FechaFin = fFin,
                    SaldoInicial = saldoIni,
                    SaldoFinal = saldoFin,
                    ArchivoOriginal = Path.GetFileName(ofd.FileName),
                    HashArchivo = hashArchivo,
                    Estatus = "IMPORTADO"
                };

                int idEstado = _conciliacionRepo.ImportarEstadoCuenta(estado, movimientos);
                MessageBox.Show(
                    $"Estado de cuenta importado correctamente (ID: {idEstado}) con {movimientos.Count} movimientos.",
                    "Importación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarEstadosYMovimientos(_cuentaSeleccionada.IdCuentaBancaria);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmEstadosCuenta.ImportarEstadoCuentaDesdeArchivo", "No se pudo importar el estado de cuenta.");
            }
        }

        private void LimpiarGrids()
        {
            if (_dgvEstadosCuenta != null) _dgvEstadosCuenta.DataSource = null;
            if (_dgvMovimientos != null) _dgvMovimientos.DataSource = null;
        }

        private static void FormatearGridEstados(DataGridView dgv)
        {
            string[] visibles =
            {
                "IdEstadoCuenta", "FechaInicio", "FechaFin", "SaldoInicial",
                "SaldoFinal", "ArchivoOriginal", "Estatus", "FechaImportacion"
            };

            foreach (DataGridViewColumn col in dgv.Columns)
                col.Visible = visibles.Contains(col.Name);

            SetCol(dgv, "IdEstadoCuenta", "ID");
            SetCol(dgv, "FechaInicio", "Fecha Inicio", "yyyy-MM-dd");
            SetCol(dgv, "FechaFin", "Fecha Fin", "yyyy-MM-dd");
            SetCol(dgv, "SaldoInicial", "Saldo Inicial", "N2", true);
            SetCol(dgv, "SaldoFinal", "Saldo Final", "N2", true);
            SetCol(dgv, "ArchivoOriginal", "Archivo");
            SetCol(dgv, "Estatus", "Estatus");
            SetCol(dgv, "FechaImportacion", "Importado", "yyyy-MM-dd HH:mm");
        }

        private static void FormatearGridMovimientos(DataGridView dgv)
        {
            string[] visibles =
            {
                "IdMovimientoBancario", "FachaOperacion", "FechaValor", "TipoMovimiento",
                "Referencia", "Descripcion", "Moneda", "Importe",
                "SaldoBancario", "EstatusConciliacion"
            };

            foreach (DataGridViewColumn col in dgv.Columns)
                col.Visible = visibles.Contains(col.Name);

            SetCol(dgv, "IdMovimientoBancario", "ID");
            SetCol(dgv, "FachaOperacion", "Fecha Operación", "yyyy-MM-dd");
            SetCol(dgv, "FechaValor", "Fecha Valor", "yyyy-MM-dd");
            SetCol(dgv, "TipoMovimiento", "Tipo");
            SetCol(dgv, "Referencia", "Referencia");
            SetCol(dgv, "Descripcion", "Descripción");
            SetCol(dgv, "Moneda", "Moneda");
            SetCol(dgv, "Importe", "Importe", "N2", true);
            SetCol(dgv, "SaldoBancario", "Saldo Bancario", "N2", true);
            SetCol(dgv, "EstatusConciliacion", "Estatus");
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

        private static Label? BuscarEtiquetaValor(List<Control> controles, string clave)
        {
            return controles.OfType<Label>()
                .FirstOrDefault(l =>
                {
                    string n = Normalizar(l.Text);
                    return n.StartsWith(clave) && l.Parent != null &&
                           (Normalizar(l.Parent.Text).Contains("datos de cuenta") ||
                            l.Parent.Controls.OfType<Label>().Any(x => Normalizar(x.Text).Contains("datos de cuenta")));
                })
                ?? controles.OfType<Label>()
                    .FirstOrDefault(l => Normalizar(l.Text).Equals(clave, StringComparison.OrdinalIgnoreCase));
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

        private static string CalcularSha256(string texto) =>
            CalcularSha256Bytes(Encoding.UTF8.GetBytes(texto));

        private static string CalcularSha256Bytes(byte[] bytes) =>
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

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
