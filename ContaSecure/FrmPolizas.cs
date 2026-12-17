using Core.Clases;
using Core.Clases.SubServicios;
using Core.Interfazes;
using Core.Logs;
using Core.Repositorios;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace ContaSecure
{
    public partial class FrmPolizas : Form
    {
        private readonly IPeriodoRepositorio _periodoRepo;
        private readonly IPolizaRepositorio _polizaRepo;
        private readonly IReporteContableRepositorio _reporteRepo;
        private readonly ICuentaContableRepositorio _cuentaRepo;
        private readonly DataTable _dtMovimientos = new DataTable();


        private ComboBox CmbPeriodo => cmb_Periodo;
        private ComboBox CmbTipoPoliza => cmb_TipoPoliza;
        private ComboBox CmbCuenta => cmb_Cuenta;
        private DateTimePicker DtpFecha => dtpFecha;
        private TextBox TxtConcepto => txt_Concepto;
        private TextBox TxtReferencia => txt_Referencia;
        private NumericUpDown NumCargo => numDebe;
        private NumericUpDown NumAbono => numHaber;
        private DataGridView DgvMovimientos => dgvMovimientos;
        private DataGridView DgvPolizas => dgvPolizas;
        private Label LblTotalDebe => lblTotalDebe;
        private Label LblTotalHaber => lblTotalHaber;
        private Label LblDiferencia => lblDiferencia;
        public FrmPolizas()
        {
            InitializeComponent();
            _periodoRepo = new PeriodoRepositorio();
            _polizaRepo = new PolizaRepositorio();
            _reporteRepo = new ReporteContableRepositorio();
            _cuentaRepo = new CuentaContableRepositorio();
            ConfigurarTablaMovimientos();
        }
        private void FrmPolizas_Load(object sender, EventArgs e)
        {
            if (!SesionActual.HaySesionActiva || SesionActual.UsuarioActivo == null)
            {
                Close();
                return;
            }

            ConfigurarControles();
            CargarCatalogos();
            CargarPolizas();
            ActualizarTotales();
        }
        private void ConfigurarTablaMovimientos()
        {
            _dtMovimientos.Columns.Add("IdCuenta", typeof(int));
            _dtMovimientos.Columns.Add("Cuenta", typeof(string));
            _dtMovimientos.Columns.Add("Referencia", typeof(string));
            _dtMovimientos.Columns.Add("Cargo", typeof(decimal));
            _dtMovimientos.Columns.Add("Abono", typeof(decimal));

            DgvMovimientos.DataSource = _dtMovimientos;
            DgvMovimientos.ReadOnly = true;
            DgvMovimientos.AllowUserToAddRows = false;
            DgvMovimientos.AllowUserToDeleteRows = false;
            DgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (DgvMovimientos.Columns["IdCuenta"] != null)
                DgvMovimientos.Columns["IdCuenta"].Visible = false;

            DgvPolizas.ReadOnly = true;
            DgvPolizas.AllowUserToAddRows = false;
            DgvPolizas.AllowUserToDeleteRows = false;
            DgvPolizas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvPolizas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CmbTipoPoliza.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbTipoPoliza.DataSource = null;
            CmbTipoPoliza.Items.Clear();
            CmbTipoPoliza.Items.AddRange(new object[] { "INGRESO", "EGRESO", "DIARIO" });
            CmbTipoPoliza.SelectedIndex = 0;
        }

        private void ConfigurarControles()
        {
            NumCargo.DecimalPlaces = 2;
            NumCargo.Minimum = 0;
            NumCargo.Maximum = 999999999.99m;

            NumAbono.DecimalPlaces = 2;
            NumAbono.Minimum = 0;
            NumAbono.Maximum = 999999999.99m;

            if (CmbTipoPoliza.Items.Count == 0)
            {
                CmbTipoPoliza.DropDownStyle = ComboBoxStyle.DropDownList;
                CmbTipoPoliza.Items.AddRange(new object[] { "INGRESO", "EGRESO", "DIARIO" });
                CmbTipoPoliza.SelectedIndex = 0;
            }

            DtpFecha.Value = DateTime.Today;
        }

        private void CargarCatalogos()
        {
            try
            {
                var periodos = (_periodoRepo.ListarTodos() ?? Enumerable.Empty<PeriodoContable>())
                .Select(p => new
                {
                    p.IdPeriodo,
                    TextoPeriodo = $"{p.Mes:00}/{p.Anio} ({p.Estado})"
                })
                .ToList();

                CmbPeriodo.DataSource = null;
                CmbPeriodo.DisplayMember = "TextoPeriodo";
                CmbPeriodo.ValueMember = "IdPeriodo";
                CmbPeriodo.DataSource = periodos;

                if (CmbPeriodo.Items.Count > 0)
                    CmbPeriodo.SelectedIndex = 0;

                var cuentas = _cuentaRepo.ListarQuePermitenMovimientos(soloActivas: true)
                .Select(c => new
                {
                    c.IdCuenta,
                    Descripcion = $"{c.CodigoCuenta} - {c.Nombre}"
                })
                .ToList();

                CmbCuenta.DisplayMember = "Descripcion";
                CmbCuenta.ValueMember = "IdCuenta";
                CmbCuenta.DataSource = cuentas;
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmPolizas.CargarCatalogos", "No se pudieron cargar los catálogos.");
            }
        }

        private void CargarPolizas()
        {
            try
            {
                int? idPeriodo = null;
                if (CmbPeriodo.SelectedValue != null && int.TryParse(CmbPeriodo.SelectedValue.ToString(), out int p))
                {
                    idPeriodo = p;
                }

                DgvPolizas.DataSource = idPeriodo.HasValue
                    ? _polizaRepo.ListarPorPeriodo(idPeriodo.Value).ToList()
                    : _reporteRepo.ObtenerEstadoPolizas(null);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmPolizas.CargarPolizas", "No se pudieron cargar las pólizas.");
            }
        }

        private void btnAgregarMovimiento_Click(object sender, EventArgs e)
        {
            string cuentaTexto = CmbCuenta.Text.Trim();
            string referencia = TxtReferencia.Text.Trim();
            decimal cargo = NumCargo.Value;
            decimal abono = NumAbono.Value;

            if (string.IsNullOrWhiteSpace(cuentaTexto))
            {
                MessageBox.Show("Selecciona o ingresa una cuenta.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idCuenta = 0;
            if (CmbCuenta.SelectedValue != null && int.TryParse(CmbCuenta.SelectedValue.ToString(), out int parsedId))
            {
                idCuenta = parsedId;
            }
            else if (int.TryParse(cuentaTexto, out int idManual))
            {
                idCuenta = idManual;
            }

            if (idCuenta <= 0)
            {
                MessageBox.Show("Selecciona una cuenta válida de la lista (o un ID de cuenta válido).",
                    "Cuenta inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((cargo <= 0 && abono <= 0) || (cargo > 0 && abono > 0))
            {
                MessageBox.Show("Ingresa un monto solo en Cargo o solo en Abono (mayor a 0).",
                    "Monto inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dtMovimientos.Rows.Add(idCuenta, cuentaTexto, referencia, cargo, abono);

            TxtReferencia.Clear();
            NumCargo.Value = 0;
            NumAbono.Value = 0;
            ActualizarTotales();
        }

        private void btnQuitarMovimiento_Click(object sender, EventArgs e)
        {
            if (DgvMovimientos.CurrentRow == null || DgvMovimientos.CurrentRow.Index < 0)
            {
                MessageBox.Show("Selecciona un movimiento para quitarlo.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dtMovimientos.Rows.RemoveAt(DgvMovimientos.CurrentRow.Index);
            ActualizarTotales();
        }

        private void ActualizarTotales()
        {
            decimal totalDebe = _dtMovimientos.AsEnumerable()
                .Sum(r => r.Field<decimal>("Cargo"));

            decimal totalHaber = _dtMovimientos.AsEnumerable()
                .Sum(r => r.Field<decimal>("Abono"));

            decimal diferencia = totalDebe - totalHaber;

            LblTotalDebe.Text = $"TotalDebe: {totalDebe.ToString("N2", CultureInfo.InvariantCulture)}";
            LblTotalHaber.Text = $"TotalHaber: {totalHaber.ToString("N2", CultureInfo.InvariantCulture)}";
            LblDiferencia.Text = $"Diferencia: {diferencia.ToString("N2", CultureInfo.InvariantCulture)}";
        }

        private void btnNuevaPoliza_Click(object sender, EventArgs e)
        {
            TxtConcepto.Clear();
            TxtReferencia.Clear();
            NumCargo.Value = 0;
            NumAbono.Value = 0;
            DtpFecha.Value = DateTime.Today;
            _dtMovimientos.Clear();
            ActualizarTotales();
        }

        private void btnGuardarPoliza_Click(object sender, EventArgs e)
        {
            try
            {
                if (CmbPeriodo.SelectedValue == null || !int.TryParse(CmbPeriodo.SelectedValue.ToString(), out int idPeriodo))
                {
                    MessageBox.Show("Selecciona un periodo contable válido.", "Dato requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string concepto = TxtConcepto.Text.Trim();
                if (string.IsNullOrWhiteSpace(concepto))
                {
                    MessageBox.Show("Escribe el concepto de la póliza.", "Dato requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_dtMovimientos.Rows.Count == 0)
                {
                    MessageBox.Show("Agrega al menos un movimiento antes de guardar.", "Sin movimientos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal totalDebe = _dtMovimientos.AsEnumerable().Sum(r => r.Field<decimal>("Cargo"));
                decimal totalHaber = _dtMovimientos.AsEnumerable().Sum(r => r.Field<decimal>("Abono"));

                if (totalDebe <= 0 || totalDebe != totalHaber)
                {
                    MessageBox.Show("La póliza debe tener cargos y abonos mayores a cero y estar cuadrada (Diferencia = 0).",
                        "Póliza no cuadrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tipoPoliza = CmbTipoPoliza.SelectedItem?.ToString() ?? "DIARIO";
                string numeroPoliza = $"{tipoPoliza[0]}-{DateTime.Now:yyyyMMddHHmmss}";
                int idUsuario = Convert.ToInt32(SesionActual.UsuarioActivo?.IdUsuario ?? 0);

                var poliza = new Poliza
                {
                    NumeroPoliza = numeroPoliza,
                    IdPeriodo = idPeriodo,
                    IdUsuario = idUsuario,
                    Fecha = DateOnly.FromDateTime(DtpFecha.Value.Date),
                    TipoPoliza = tipoPoliza,
                    Concepto = concepto,
                    Estatus = "BORRADOR"
                };

                var detalles = new List<DetallePoliza>();
                foreach (DataRow row in _dtMovimientos.Rows)
                {
                    decimal cargo = row.Field<decimal>("Cargo");
                    decimal abono = row.Field<decimal>("Abono");
                    string refMov = row.Field<string>("Referencia") ?? string.Empty;

                    detalles.Add(new DetallePoliza
                    {
                        IdCuenta = row.Field<int>("IdCuenta"),
                        IdCFDI = null,
                        Moneda = "MXN",
                        TipoCambio = 1.000000m,
                        CargoMoneda = cargo,
                        AbonoMoneda = abono,
                        Cargo = cargo,
                        Abono = abono,
                        Referencia = string.IsNullOrWhiteSpace(refMov) ? null : refMov,
                        Concepto = concepto
                    });
                }

                int nuevoId = _polizaRepo.CrearPoliza(poliza, detalles);

                MessageBox.Show(
                    $"Póliza {numeroPoliza} (ID: {nuevoId}) guardada en estado BORRADOR.",
                    "Póliza guardada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnNuevaPoliza_Click(sender, e);
                CargarPolizas();
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmPolizas.btnGuardarPoliza_Click", "No se pudo guardar la póliza.");
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarCatalogos();
            CargarPolizas();
            ActualizarTotales();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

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
