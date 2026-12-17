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
using System.Text;
using System.Windows.Forms;

namespace ContaSecure
{
    public partial class FrmConciliacionBancaria : Form
    {
        private readonly IConciliacionRepositorio _conciliacionRepo;
        private readonly int _idUsuarioActual;

        private List<CuentaBancaria> _cuentas = new();
        private CuentaBancaria? _cuentaSeleccionada;
        private long? _movimientoSeleccionadoId;
        private int? _candidatoCfdiSeleccionadoId;
        private bool _cargandoCombos;

        public FrmConciliacionBancaria()
            : this(new ConcilacionRepositorio(), ObtenerIdUsuarioDesdeSesion())
        {
        }

        public FrmConciliacionBancaria(int idUsuarioActual)
            : this(new ConcilacionRepositorio(), idUsuarioActual)
        {
        }

        public FrmConciliacionBancaria(IConciliacionRepositorio conciliacionRepo, int idUsuarioActual = 1)
        {
            InitializeComponent();
            _conciliacionRepo = conciliacionRepo ?? throw new ArgumentNullException(nameof(conciliacionRepo));
            _idUsuarioActual = idUsuarioActual > 0 ? idUsuarioActual : 1;

            ConfigurarRangosNumericos();
            ConfigurarEventos();
        }

        private static int ObtenerIdUsuarioDesdeSesion()
        {
            object? usuario = SesionActual.UsuarioActivo;
            if (usuario == null) return 1;

            var prop = usuario.GetType().GetProperty("IdUsuario")
                       ?? usuario.GetType().GetProperty("ID_USUARIO")
                       ?? usuario.GetType().GetProperty("Id");

            if (prop?.GetValue(usuario) != null &&
                int.TryParse(prop.GetValue(usuario)!.ToString(), out int id) &&
                id > 0)
            {
                return id;
            }

            return 1;
        }

        private void ConfigurarRangosNumericos()
        {
            numericUpDown1.DecimalPlaces = 2;
            numericUpDown1.Minimum = 0m;
            numericUpDown1.Maximum = 999999999999.99m;

            numericUpDown2.DecimalPlaces = 2;
            numericUpDown2.Minimum = -999999999999.99m;
            numericUpDown2.Maximum = 999999999999.99m;
        }

        private void ConfigurarEventos()
        {
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;

            btnRefrescar.Click += (_, _) => RefrescarTodo();
            btnConciliacionAutomatica.Click += (_, _) => EjecutarConciliacionAutomatica();
            btnConciliarSeleccion.Click += (_, _) => EjecutarConciliacionManual();
            btnCancelarConciliacion.Click += (_, _) => CancelarConciliacionSeleccionada();
            btnVolver.Click += (_, _) => Close();

            dgvMovimientosPendientes.SelectionChanged += DgvMovimientosPendientes_SelectionChanged;
            dgvCandidatos.SelectionChanged += DgvCandidatos_SelectionChanged;
            numericUpDown1.ValueChanged += (_, _) => RecalcularDiferencia();
        }

        private void FrmConciliacionBancaria_Load(object sender, EventArgs e)
        {
            InicializarEstatus();
            CargarCuentasBancarias();
            CargarPolizasDisponibles();
            RefrescarTodo();
        }

        private void InicializarEstatus()
        {
            _cargandoCombos = true;
            try
            {
                if (comboBox2.Items.Count == 0)
                {
                    comboBox2.Items.AddRange(new object[]
                    {
                        "PENDIENTES_ACTIVOS",
                        "PENDIENTE",
                        "PARCIAL",
                        "REVISAR",
                        "CONCILIADO",
                        "TODOS"
                    });
                }
                comboBox2.SelectedIndex = 0;
            }
            finally
            {
                _cargandoCombos = false;
            }
        }

        private void CargarCuentasBancarias()
        {
            _cargandoCombos = true;
            try
            {
                _cuentas = _conciliacionRepo.ListarCuentasBancarias(soloActivas: true).ToList();

                comboBox1.DataSource = null;
                comboBox1.DisplayMember = nameof(CuentaBancaria.NombreCuenta);
                comboBox1.ValueMember = nameof(CuentaBancaria.IdCuentaBancaria);
                comboBox1.DataSource = _cuentas;

                if (_cuentas.Count > 0)
                {
                    comboBox1.SelectedIndex = 0;
                    _cuentaSeleccionada = _cuentas[0];
                }
                else
                {
                    _cuentaSeleccionada = null;
                }
            }
            catch (Exception ex)
            {
                RegistrarYMostrarError(ex, "FrmConciliacionBancaria.CargarCuentasBancarias",
                    "Error al cargar las cuentas bancarias.");
            }
            finally
            {
                _cargandoCombos = false;
            }
        }

        private void CargarPolizasDisponibles()
        {
            try
            {
                DataTable dt = _conciliacionRepo.ListarPolizasDisponibles();
                comboBox3.DataSource = null;
                comboBox3.DisplayMember = "DESCRIPCION_POLIZA";
                comboBox3.ValueMember = "ID_POLIZA";
                comboBox3.DataSource = dt;
                if (dt.Rows.Count > 0)
                    comboBox3.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ErrorLogger.Registrar(ex, "FrmConciliacionBancaria.CargarPolizasDisponibles",
                    SesionActual.UsuarioActivo?.Correo);
            }
        }

        private void ComboBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargandoCombos) return;
            _cuentaSeleccionada = comboBox1.SelectedItem as CuentaBancaria;
            RefrescarTodo();
        }

        private void ComboBox2_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargandoCombos) return;
            CargarMovimientosPendientes();
        }

        private void RefrescarTodo()
        {
            CargarResumenCuenta();
            CargarMovimientosPendientes();
            CargarCandidatosConciliacion();
            CargarConciliaciones();
        }

        private void CargarResumenCuenta()
        {
            if (_cuentaSeleccionada == null)
            {
                lblMovimientosConciliados.Text = "Movimientos Conciliados: 0";
                lblPendientes.Text = "Pendientes: 0";
                lblImportes.Text = "Importes: Conc $0.00 | Pend $0.00";
                return;
            }

            try
            {
                DataTable dt = _conciliacionRepo.ObtenerResumenConciliacion(_cuentaSeleccionada.IdCuentaBancaria);
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    int conciliados = Convert.ToInt32(r["CONCILIADOS"]);
                    int pendientes = Convert.ToInt32(r["PENDIENTES"]);
                    decimal impConc = Convert.ToDecimal(r["IMP_CONCILIADO"]);
                    decimal impPend = Convert.ToDecimal(r["IMP_PENDIENTE"]);

                    lblMovimientosConciliados.Text = $"Movimientos Conciliados: {conciliados}";
                    lblPendientes.Text = $"Pendientes: {pendientes}";
                    lblImportes.Text = $"Importes: Conc ${impConc:N2} | Pend ${impPend:N2}";
                }
                else
                {
                    lblMovimientosConciliados.Text = "Movimientos Conciliados: 0";
                    lblPendientes.Text = "Pendientes: 0";
                    lblImportes.Text = "Importes: Conc $0.00 | Pend $0.00";
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Registrar(ex, "FrmConciliacionBancaria.CargarResumenCuenta",
                    SesionActual.UsuarioActivo?.Correo);
            }
        }

        private void CargarMovimientosPendientes()
        {
            if (_cuentaSeleccionada == null)
            {
                dgvMovimientosPendientes.DataSource = null;
                _movimientoSeleccionadoId = null;
                return;
            }

            try
            {
                string filtroEstatus = comboBox2.SelectedItem?.ToString() ?? "PENDIENTES_ACTIVOS";
                DataTable dt = _conciliacionRepo.ListarMovimientosParaConciliar(
                    _cuentaSeleccionada.IdCuentaBancaria, filtroEstatus);

                dgvMovimientosPendientes.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    _movimientoSeleccionadoId = null;
                    numericUpDown1.Value = 0m;
                    numericUpDown2.Value = 0m;
                    CargarCandidatosConciliacion();
                }
            }
            catch (Exception ex)
            {
                RegistrarYMostrarError(ex, "FrmConciliacionBancaria.CargarMovimientosPendientes",
                    "Error al cargar los movimientos bancarios.");
            }
        }

        private void CargarCandidatosConciliacion()
        {
            if (!_movimientoSeleccionadoId.HasValue)
            {
                dgvCandidatos.DataSource = null;
                _candidatoCfdiSeleccionadoId = null;
                return;
            }

            try
            {
                dgvCandidatos.DataSource = _conciliacionRepo.ListarCandidatosConciliacion(
                    _movimientoSeleccionadoId.Value);
            }
            catch (Exception ex)
            {
                RegistrarYMostrarError(ex, "FrmConciliacionBancaria.CargarCandidatosConciliacion",
                    "Error al cargar los candidatos de conciliación.");
            }
        }

        private void CargarConciliaciones()
        {
            if (_cuentaSeleccionada == null)
            {
                dgvConciliaciones.DataSource = null;
                return;
            }

            try
            {
                dgvConciliaciones.DataSource = _conciliacionRepo.ListarConciliacionesPorCuenta(
                    _cuentaSeleccionada.IdCuentaBancaria);
            }
            catch (Exception ex)
            {
                RegistrarYMostrarError(ex, "FrmConciliacionBancaria.CargarConciliaciones",
                    "Error al cargar las conciliaciones registradas.");
            }
        }

        private void DgvMovimientosPendientes_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMovimientosPendientes.CurrentRow?.DataBoundItem is not DataRowView rowView ||
                !rowView.Row.Table.Columns.Contains("ID_MOVIMIENTO_BANCARIO"))
            {
                _movimientoSeleccionadoId = null;
                return;
            }

            if (long.TryParse(rowView["ID_MOVIMIENTO_BANCARIO"]?.ToString(), out long idMov))
            {
                _movimientoSeleccionadoId = idMov;

                if (rowView.Row.Table.Columns.Contains("IMPORTE") &&
                    decimal.TryParse(rowView["IMPORTE"]?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal imp))
                {
                    numericUpDown1.Value = Math.Clamp(imp, numericUpDown1.Minimum, numericUpDown1.Maximum);
                }

                CargarCandidatosConciliacion();
                RecalcularDiferencia();
            }
        }

        private void DgvCandidatos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCandidatos.CurrentRow?.DataBoundItem is not DataRowView rowView ||
                !rowView.Row.Table.Columns.Contains("ID_CFDI"))
            {
                _candidatoCfdiSeleccionadoId = null;
                RecalcularDiferencia();
                return;
            }

            _candidatoCfdiSeleccionadoId = int.TryParse(rowView["ID_CFDI"]?.ToString(), out int idCfdi)
                ? idCfdi
                : null;

            RecalcularDiferencia();
        }

        private void RecalcularDiferencia()
        {
            decimal importeConciliar = numericUpDown1.Value;
            decimal importeBase = importeConciliar;

            if (dgvCandidatos.CurrentRow?.DataBoundItem is DataRowView candRow &&
                candRow.Row.Table.Columns.Contains("TOTAL_MONEDA") &&
                decimal.TryParse(candRow["TOTAL_MONEDA"]?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal totalCfdi))
            {
                importeBase = totalCfdi;
            }

            decimal diferencia = importeConciliar - importeBase;
            numericUpDown2.Value = Math.Clamp(diferencia, numericUpDown2.Minimum, numericUpDown2.Maximum);
        }

        private int? ObtenerIdPolizaSeleccionada()
        {
            if (comboBox3.SelectedValue == null || comboBox3.SelectedValue == DBNull.Value)
                return null;

            return int.TryParse(comboBox3.SelectedValue.ToString(), out int idPol) && idPol > 0
                ? idPol
                : null;
        }

        private void EjecutarConciliacionManual()
        {
            if (!_movimientoSeleccionadoId.HasValue)
            {
                MessageBox.Show("Selecciona un movimiento bancario en la pestaña Movimientos Pendientes.",
                    "Sin movimiento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal importe = numericUpDown1.Value;
            if (importe <= 0m)
            {
                MessageBox.Show("El importe a conciliar debe ser mayor a cero.",
                    "Importe inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? idCfdi = _candidatoCfdiSeleccionadoId;
            int? idPoliza = ObtenerIdPolizaSeleccionada();

            if (!idCfdi.HasValue && !idPoliza.HasValue)
            {
                MessageBox.Show("Selecciona un CFDI candidato o una Póliza antes de conciliar.",
                    "Falta referencia contable/fiscal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? obs = string.IsNullOrWhiteSpace(textBox1.Text)
                ? null
                : textBox1.Text.Trim();

            try
            {
                _conciliacionRepo.ConciliarMovimiento(
                    _movimientoSeleccionadoId.Value,
                    idCfdi,
                    idPoliza,
                    _idUsuarioActual,
                    importe,
                    "MANUAL",
                    obs);

                MessageBox.Show("Movimiento conciliado correctamente.", "Conciliación manual",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Clear();
                RefrescarTodo();
            }
            catch (Exception ex)
            {
                RegistrarYMostrarError(ex, "FrmConciliacionBancaria.EjecutarConciliacionManual",
                    "No se pudo conciliar el movimiento.");
            }
        }

        private void EjecutarConciliacionAutomatica()
        {
            if (_cuentaSeleccionada == null)
            {
                MessageBox.Show("Selecciona una cuenta bancaria primero.", "Sin cuenta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int conciliados = _conciliacionRepo.EjecutarConciliacionAutomatica(
                    _cuentaSeleccionada.IdCuentaBancaria,
                    _idUsuarioActual);

                MessageBox.Show($"Conciliación automática finalizada. Movimientos conciliados: {conciliados}.",
                    "Conciliación automática", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarTodo();
            }
            catch (Exception ex)
            {
                RegistrarYMostrarError(ex, "FrmConciliacionBancaria.EjecutarConciliacionAutomatica",
                    "Error en la conciliación automática.");
            }
        }

        private void CancelarConciliacionSeleccionada()
        {
            if (dgvConciliaciones.CurrentRow?.DataBoundItem is not DataRowView row ||
                !row.Row.Table.Columns.Contains("ID_CONCILIACION"))
            {
                MessageBox.Show("Selecciona una conciliación en la pestaña Conciliaciones.",
                    "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!long.TryParse(row["ID_CONCILIACION"]?.ToString(), out long idConciliacion))
                return;

            var resp = MessageBox.Show(
                $"¿Deseas cancelar la conciliación ID {idConciliacion}?",
                "Confirmar cancelación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resp != DialogResult.Yes) return;

            try
            {
                _conciliacionRepo.CancelarConciliacion(idConciliacion);
                MessageBox.Show("Conciliación cancelada.", "Cancelación",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarTodo();
            }
            catch (Exception ex)
            {
                RegistrarYMostrarError(ex, "FrmConciliacionBancaria.CancelarConciliacionSeleccionada",
                    "No se pudo cancelar la conciliación.");
            }
        }

        private static void RegistrarYMostrarError(Exception ex, string origen, string encabezado)
        {
            string rutaLog = ErrorLogger.Registrar(ex, origen, SesionActual.UsuarioActivo?.Correo);
            MessageBox.Show(
                $"{encabezado}\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog guardado en:\n{rutaLog}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
