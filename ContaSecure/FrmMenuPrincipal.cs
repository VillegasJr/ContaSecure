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
    public partial class FrmMenuPrincipal : Form
    {
        private readonly IReporteContableRepositorio _reporteRepo;
        public FrmMenuPrincipal()
        {
            InitializeComponent();
            _reporteRepo = new ReporteContableRepositorio();
        }
        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            if (!SesionActual.HaySesionActiva || SesionActual.UsuarioActivo == null)
            {
                Close();
                return;
            }

            // Ajusta estos dos nombres si en tu diseñador tienen otro (Name)
            lb_UsuarioActivo.Text = SesionActual.UsuarioActivo.Nombre;
            lb_RolUsuario.Text = SesionActual.UsuarioActivo.Rol;

            AplicarPermisosPorRol();
            CargarResumenEnGrid();
        }
        private void AplicarPermisosPorRol()
        {
            bool esAdmin = SesionActual.TieneRol("ADMINISTRADOR");
            bool esContador = SesionActual.TieneRol("CONTADOR");
            bool esAuxiliar = SesionActual.TieneRol("AUXILIAR");
            bool esAuditor = SesionActual.TieneRol("AUDITOR");

            btn_Periodos.Enabled = esAdmin || esContador;
            btn_Polizas.Enabled = esAdmin || esContador || esAuxiliar;
            btn_Cfdi.Enabled = esAdmin || esContador || esAuxiliar;
            btn_PagosCFDI.Enabled = esAdmin || esContador;
            btn_EstadoDeCuenta.Enabled = esAdmin || esContador || esAuxiliar;
            btn_Conciliacion.Enabled = esAdmin || esContador;
            btn_Reportes.Enabled = esAdmin || esContador || esAuditor;
            btn_Auditoria_Catalogos.Enabled = esAdmin || esAuditor;
        }
        private void CargarResumenEnGrid()
        {
            try
            {
                if (SesionActual.TieneRol("AUDITOR") && !SesionActual.TieneRol("ADMINISTRADOR"))
                {
                    dataGridView1.DataSource = _reporteRepo.ObtenerAuditoriaGeneral(top: 50);
                }
                else
                {
                    dataGridView1.DataSource = _reporteRepo.ObtenerResumenConciliaciones();
                }

                if (dataGridView1.Columns.Contains("ID_CUENTA_BANCARIA") && dataGridView1.Columns["ID_CUENTA_BANCARIA"] != null)
                    dataGridView1.Columns["ID_CUENTA_BANCARIA"]!.Visible = false;

                if (dataGridView1.Columns.Contains("ID_AUDITORIA") && dataGridView1.Columns["ID_AUDITORIA"] != null)
                    dataGridView1.Columns["ID_AUDITORIA"]!.Visible = false;
            }
            catch (Exception ex)
            {
                string rutaLog = ErrorLogger.Registrar(
                    ex,
                    "FrmMenuPrincipal.CargarResumenEnGrid",
                    SesionActual.UsuarioActivo?.Correo
                );

                MessageBox.Show(
                    $"No se pudo cargar el resumen inicial.\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog guardado en:\n{rutaLog}",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
        private void AbrirModulo<TForm>() where TForm : Form, new()
        {
            try
            {
                this.Hide();
                using var ventana = new TForm();
                ventana.ShowDialog();
                CargarResumenEnGrid();
            }
            catch (Exception ex)
            {
                string rutaLog = ErrorLogger.Registrar(
                    ex,
                    $"FrmMenuPrincipal.AbrirModulo<{typeof(TForm).Name}>",
                    SesionActual.UsuarioActivo?.Correo
                );

                MessageBox.Show(
                    $"No se pudo abrir el módulo solicitado.\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog guardado en:\n{rutaLog}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    this.Show();
                    this.BringToFront();
                }
            }
        }
        
        private void btn_Periodos_Click(object sender, EventArgs e)
            => AbrirModulo<FrmPeriodosContables>();
        private void btn_Polizas_Click(object sender, EventArgs e)
            => AbrirModulo<FrmPolizas>();
        private void btn_Cfdi_Click(object sender, EventArgs e)
            => AbrirModulo<FrmCfdi>();

        private void btn_PagosCFDI_Click(object sender, EventArgs e)
            => AbrirModulo<FrmPagosCfdi>();

        private void btn_EstadoDeCuenta_Click(object sender, EventArgs e)
            => AbrirModulo<FrmEstadosCuenta>();

        private void btn_Conciliacion_Click(object sender, EventArgs e)
            => AbrirModulo<FrmConciliacionBancaria>();

        private void btn_Reportes_Click(object sender, EventArgs e)
            => AbrirModulo<FrmReportesContables>();

        private void btn_Auditoria_Catalogos_Click(object sender, EventArgs e)
            => AbrirModulo<FrmAuditoriaYCatalogos>();
        private void btn_CerrarSesion_Click(object sender, EventArgs e)
        {
            SesionActual.CerrarSesion();
            Close();
        }
    }
}
