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
    public partial class FrmReportesContables : Form
    {
        private readonly IReporteContableRepositorio _reporteRepo;
        private readonly IPeriodoRepositorio _periodoRepo;

        private DataTable? _tablaActual;
        private DateTime _fechaDesdeInicial;
        private DateTime _fechaHastaInicial;
        private bool _cargandoControles;

        private ComboBox CmbTipoReporte => comboBox1;
        private ComboBox CmbPeriodo => comboBox2;
        private DateTimePicker DtpFechaDesde => dateTimePicker1;
        private DateTimePicker DtpFechaHasta => dateTimePicker2;
        private DataGridView DgvReporte => dgvReporte;
        private Label LblResumen => lblResumenReporte;

        private sealed class OpcionReporte
        {
            public string Clave { get; init; } = string.Empty;
            public string Nombre { get; init; } = string.Empty;
            public bool UsaPeriodo { get; init; }
            public override string ToString() => Nombre;
        }

        public FrmReportesContables()
        {
            InitializeComponent();
            _reporteRepo = new ReporteContableRepositorio();
            _periodoRepo = new PeriodoRepositorio();

            Load += FrmReportesContables_Load;
            btnGenerarReporte.Click += btnGenerarReporte_Click;
            btnExportarCSV.Click += btnExportarCSV_Click;
            btnVolver.Click += btnVolver_Click;
            CmbTipoReporte.SelectedIndexChanged += CmbTipoReporte_SelectedIndexChanged;
        }

        private void FrmReportesContables_Load(object? sender, EventArgs e)
        {
            if (!SesionActual.HaySesionActiva || SesionActual.UsuarioActivo == null)
            {
                Close();
                return;
            }

            _cargandoControles = true;
            try
            {
                ConfigurarGrid();
                ConfigurarFechas();
                CargarTiposReporte();
                CargarPeriodos();
                ActualizarEstadoControles();
                LblResumen.Text = "Selecciona un tipo de reporte y haz clic en Generar Reporte.";
            }
            finally
            {
                _cargandoControles = false;
            }
        }

        private void ConfigurarGrid()
        {
            DgvReporte.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            DgvReporte.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            DgvReporte.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            DgvReporte.ReadOnly = true;
            DgvReporte.AllowUserToAddRows = false;
            DgvReporte.AllowUserToDeleteRows = false;
            DgvReporte.AllowUserToResizeRows = false;
            DgvReporte.MultiSelect = false;
            DgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void ConfigurarFechas()
        {
            DateTime hoy = DateTime.Today;
            DateTime inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

            _fechaDesdeInicial = inicioMes;
            _fechaHastaInicial = hoy;

            DtpFechaDesde.Value = inicioMes;
            DtpFechaHasta.Value = hoy;
        }

        private void CargarTiposReporte()
        {
            var opciones = new List<OpcionReporte>
            {
                new() { Clave = "ESTADO_POLIZAS", Nombre = "Estado de Pólizas", UsaPeriodo = true },
                new() { Clave = "BALANZA", Nombre = "Balanza de Comprobación", UsaPeriodo = true },
                new() { Clave = "CFDI_PENDIENTES", Nombre = "CFDIs Pendientes", UsaPeriodo = false },
                new() { Clave = "CONTROL_CFDI_PAGOS", Nombre = "Control CFDI y Pagos", UsaPeriodo = false },
                new() { Clave = "MOV_PENDIENTES", Nombre = "Movimientos Bancarios Pendientes", UsaPeriodo = false },
                new() { Clave = "CANDIDATOS_CONC", Nombre = "Candidatos de Conciliación", UsaPeriodo = false },
                new() { Clave = "RESUMEN_CONC", Nombre = "Resumen de Conciliaciones", UsaPeriodo = false },
                new() { Clave = "AUDITORIA", Nombre = "Auditoría General", UsaPeriodo = false }
            };

            CmbTipoReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbTipoReporte.DataSource = null;
            CmbTipoReporte.DisplayMember = nameof(OpcionReporte.Nombre);
            CmbTipoReporte.ValueMember = nameof(OpcionReporte.Clave);
            CmbTipoReporte.DataSource = opciones;
            CmbTipoReporte.SelectedIndex = 0;
        }

        private void CargarPeriodos()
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

                CmbPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
                CmbPeriodo.DataSource = null;
                CmbPeriodo.DisplayMember = "TextoPeriodo";
                CmbPeriodo.ValueMember = "IdPeriodo";
                CmbPeriodo.DataSource = periodos;

                if (CmbPeriodo.Items.Count > 0)
                    CmbPeriodo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmReportesContables.CargarPeriodos", "No se pudieron cargar los periodos contables.");
            }
        }

        private void CmbTipoReporte_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargandoControles)
                return;

            ActualizarEstadoControles();
        }

        private void ActualizarEstadoControles()
        {
            if (CmbTipoReporte.SelectedItem is not OpcionReporte opcion)
                return;

            CmbPeriodo.Enabled = opcion.UsaPeriodo && CmbPeriodo.Items.Count > 0;
        }

        private void btnGenerarReporte_Click(object? sender, EventArgs e)
        {
            try
            {
                if (CmbTipoReporte.SelectedItem is not OpcionReporte opcion)
                {
                    MessageBox.Show("Selecciona un tipo de reporte.", "Dato requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime desde = DtpFechaDesde.Value.Date;
                DateTime hasta = DtpFechaHasta.Value.Date;
                if (desde > hasta)
                {
                    MessageBox.Show("La 'Fecha Desde' no puede ser mayor que la 'Fecha Hasta'.",
                        "Rango de fechas inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? idPeriodoSeleccionado = null;
                if (CmbPeriodo.SelectedValue != null && int.TryParse(CmbPeriodo.SelectedValue.ToString(), out int pVal))
                {
                    idPeriodoSeleccionado = pVal;
                }

                DataTable dt = opcion.Clave switch
                {
                    "ESTADO_POLIZAS" => _reporteRepo.ObtenerEstadoPolizas(idPeriodoSeleccionado),
                    "BALANZA" => ObtenerBalanzaSegura(idPeriodoSeleccionado),
                    "CFDI_PENDIENTES" => _reporteRepo.ObtenerCfdiPendientes(),
                    "CONTROL_CFDI_PAGOS" => _reporteRepo.ObtenerControlCfdiPagos(),
                    "MOV_PENDIENTES" => _reporteRepo.ObtenerMovimientosPendientes(null),
                    "CANDIDATOS_CONC" => _reporteRepo.ObtenerCandidatosConciliacion(null),
                    "RESUMEN_CONC" => _reporteRepo.ObtenerResumenConciliaciones(),
                    "AUDITORIA" => _reporteRepo.ObtenerAuditoriaGeneral(null, 200),
                    _ => new DataTable()
                };

                bool filtroFechaModificado = desde != _fechaDesdeInicial || hasta != _fechaHastaInicial;
                if (filtroFechaModificado)
                {
                    dt = AplicarFiltroFechaSiExiste(dt, desde, hasta);
                }

                _tablaActual = dt;
                DgvReporte.DataSource = null;
                DgvReporte.DataSource = _tablaActual;

                LblResumen.Text = ConstruirResumen(opcion.Clave, opcion.Nombre, _tablaActual);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmReportesContables.btnGenerarReporte_Click", "No se pudo generar el reporte.");
            }
        }

        private int? ObtenerIdPeriodoObligatorio(int? idPeriodoSeleccionado)
        {
            if (idPeriodoSeleccionado.HasValue)
                return idPeriodoSeleccionado.Value;

            MessageBox.Show("Selecciona un periodo contable para generar la Balanza de Comprobación.",
                "Periodo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        private DataTable ObtenerBalanzaSegura(int? idPeriodoSeleccionado)
        {
            int? idPeriodo = ObtenerIdPeriodoObligatorio(idPeriodoSeleccionado);
            if (!idPeriodo.HasValue)
                return new DataTable();

            return _reporteRepo.ObtenerBalanzaComprobacion(idPeriodo.Value);
        }

        private static DataTable AplicarFiltroFechaSiExiste(DataTable origen, DateTime desde, DateTime hasta)
        {
            if (origen.Rows.Count == 0)
                return origen;

            string[] columnasFecha = { "FECHA", "FECHA_EMISION", "FECHA_OPERACION", "FECHA_CONCILIACION", "FECHA_OPERACION_LOG" };
            DataColumn? colFecha = origen.Columns
                .Cast<DataColumn>()
                .FirstOrDefault(c => columnasFecha.Contains(c.ColumnName.ToUpperInvariant()));

            if (colFecha == null)
                return origen;

            DataTable clon = origen.Clone();
            foreach (DataRow fila in origen.Rows)
            {
                if (fila[colFecha] == DBNull.Value)
                    continue;

                if (DateTime.TryParse(fila[colFecha].ToString(), out DateTime fechaValor))
                {
                    DateTime soloFecha = fechaValor.Date;
                    if (soloFecha >= desde && soloFecha <= hasta)
                        clon.ImportRow(fila);
                }
            }

            return clon;
        }

        private static string ConstruirResumen(string clave, string nombreReporte, DataTable dt)
        {
            int totalFilas = dt.Rows.Count;
            if (totalFilas == 0)
                return $"{nombreReporte}: 0 registros.";

            string sumaCargo = SumarColumna(dt, "TOTAL_CARGOS");
            string sumaAbono = SumarColumna(dt, "TOTAL_ABONOS");
            string sumaSaldo = SumarColumna(dt, "SALDO_ACTUAL");
            string sumaImporte = SumarColumna(dt, "IMPORTE");
            string sumaTotalMoneda = SumarColumna(dt, "TOTAL_MONEDA");
            string sumaSaldoPend = SumarColumna(dt, "SALDO_PENDIENTE_MONEDA");
            string sumaConciliado = SumarColumna(dt, "IMPORTE_CONCILIADO");
            string sumaPendiente = SumarColumna(dt, "IMPORTE_PENDIENTE");

            return clave switch
            {
                "ESTADO_POLIZAS" => $"Pólizas: {totalFilas} | Cargos: ${sumaCargo} | Abonos: ${sumaAbono}",
                "BALANZA" => $"Cuentas: {totalFilas} | Cargos: ${sumaCargo} | Abonos: ${sumaAbono} | Saldo: ${sumaSaldo}",
                "CFDI_PENDIENTES" => $"CFDIs Pendientes: {totalFilas} | Total: ${sumaTotalMoneda} | Saldo Pendiente: ${sumaSaldoPend}",
                "CONTROL_CFDI_PAGOS" => $"CFDIs: {totalFilas} | Total: ${sumaTotalMoneda} | Saldo Pendiente: ${sumaSaldoPend}",
                "MOV_PENDIENTES" => $"Movimientos Pendientes: {totalFilas} | Importe: ${sumaImporte}",
                "RESUMEN_CONC" => $"Cuentas: {totalFilas} | Conciliado: ${sumaConciliado} | Pendiente: ${sumaPendiente}",
                _ => $"{nombreReporte}: {totalFilas} registros."
            };
        }

        private static string SumarColumna(DataTable dt, string nombreColumna)
        {
            if (!dt.Columns.Contains(nombreColumna))
                return "0.00";

            decimal total = 0m;
            foreach (DataRow row in dt.Rows)
            {
                if (row[nombreColumna] != DBNull.Value &&
                    decimal.TryParse(row[nombreColumna].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v))
                {
                    total += v;
                }
                else if (row[nombreColumna] != DBNull.Value &&
                         decimal.TryParse(row[nombreColumna].ToString(), out decimal vLocal))
                {
                    total += vLocal;
                }
            }

            return total.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void btnExportarCSV_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_tablaActual == null || _tablaActual.Rows.Count == 0)
                {
                    MessageBox.Show("Primero genera un reporte con datos para exportar.",
                        "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nombreBase = CmbTipoReporte.SelectedValue?.ToString() ?? "Reporte";
                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Archivo CSV (*.csv)|*.csv",
                    FileName = $"{nombreBase}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                    Title = "Exportar Reporte a CSV"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder sb = new StringBuilder();

                string[] encabezados = _tablaActual.Columns
                    .Cast<DataColumn>()
                    .Select(c => EscaparCsv(c.ColumnName))
                    .ToArray();
                sb.AppendLine(string.Join(",", encabezados));

                foreach (DataRow fila in _tablaActual.Rows)
                {
                    string[] celdas = _tablaActual.Columns
                        .Cast<DataColumn>()
                        .Select(c => EscaparCsv(fila[c] == DBNull.Value ? string.Empty : fila[c].ToString() ?? string.Empty))
                        .ToArray();
                    sb.AppendLine(string.Join(",", celdas));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

                MessageBox.Show("Reporte exportado correctamente a CSV.", "Exportación exitosa",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MostrarError(ex, "FrmReportesContables.btnExportarCSV_Click", "No se pudo exportar el CSV.");
            }
        }

        private static string EscaparCsv(string valor)
        {
            if (valor.Contains('"') || valor.Contains(',') || valor.Contains('\n') || valor.Contains('\r'))
            {
                return $"\"{valor.Replace("\"", "\"\"")}\"";
            }
            return valor;
        }

        private void btnVolver_Click(object? sender, EventArgs e)
        {
            Close();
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
