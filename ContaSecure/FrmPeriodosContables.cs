using Core.Clases;
using Core.Clases.SubServicios;
using Core.Interfazes;
using Core.Logs;
using Core.Repositorios;
using System;
using System.Windows.Forms;

namespace ContaSecure
{
    public partial class FrmPeriodosContables : Form
    {
        private readonly IPeriodoRepositorio _periodoRepo;

        public FrmPeriodosContables()
        {
            InitializeComponent();
            _periodoRepo = new PeriodoRepositorio();
        }

        private void FrmPeriodosContables_Load(object sender, EventArgs e)
        {
            if (!SesionActual.HaySesionActiva || SesionActual.UsuarioActivo == null)
            {
                Close();
                return;
            }

            ConfigurarControles();
            CargarPeriodos();
        }

        private void ConfigurarControles()
        {
            numericUpDown1.Minimum = 2020;
            numericUpDown1.Maximum = 2040;
            numericUpDown1.Value = Math.Clamp(DateTime.Today.Year, 2020, 2040);

            if (comboBox1.Items.Count == 0)
            {
                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                for (int m = 1; m <= 12; m++)
                    comboBox1.Items.Add(m);
            }

            if (comboBox1.SelectedItem == null)
                comboBox1.SelectedItem = DateTime.Today.Month;
        }

        private void CargarPeriodos()
        {
            try
            {
                dataGridView1.DataSource = _periodoRepo.ListarTodos();
            }
            catch (Exception ex)
            {
                string rutaLog = ErrorLogger.Registrar(
                    ex,
                    "FrmPeriodosContables.CargarPeriodos",
                    SesionActual.UsuarioActivo?.Correo
                );

                MessageBox.Show(
                    $"No se pudieron cargar los periodos contables.\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog: {rutaLog}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCrearPeriodo_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem == null || !int.TryParse(comboBox1.SelectedItem.ToString(), out int mes))
                {
                    MessageBox.Show(
                        "Selecciona un mes válido (1 a 12).",
                        "Dato requerido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int anio = Convert.ToInt32(numericUpDown1.Value);

                _periodoRepo.CrearPeriodo(anio, mes);

                MessageBox.Show(
                    $"Periodo {mes:00}/{anio} creado correctamente.",
                    "Periodo creado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CargarPeriodos();
            }
            catch (Exception ex)
            {
                string rutaLog = ErrorLogger.Registrar(
                    ex,
                    "FrmPeriodosContables.btnCrearPeriodo_Click",
                    SesionActual.UsuarioActivo?.Correo
                );

                MessageBox.Show(
                    $"No se pudo crear el periodo contable.\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog: {rutaLog}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCerrarPeriodo_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Selecciona un periodo de la tabla para cerrarlo.",
                        "Sin selección",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                var fila = dataGridView1.CurrentRow;

                // Cambio aquí: busca IdPeriodo o ID_PERIODO sin lanzar excepción si no existe el nombre exacto
                object? valorId = fila.Cells.Cast<DataGridViewCell>()
                    .FirstOrDefault(c => c.OwningColumn.Name.Equals("IdPeriodo", StringComparison.OrdinalIgnoreCase)
                                        || c.OwningColumn.Name.Equals("ID_PERIODO", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                if (valorId == null || !int.TryParse(valorId.ToString(), out int idPeriodo))
                {
                    MessageBox.Show(
                        "No se pudo identificar el ID del periodo seleccionado.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Cambio aquí: busca Estado o ESTADO de forma segura
                string? estadoActual = fila.Cells.Cast<DataGridViewCell>()
                    .FirstOrDefault(c => c.OwningColumn.Name.Equals("Estado", StringComparison.OrdinalIgnoreCase)
                                        || c.OwningColumn.Name.Equals("ESTADO", StringComparison.OrdinalIgnoreCase))
                    ?.Value?.ToString();

                if (string.Equals(estadoActual, "CERRADO", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Ese periodo ya se encuentra CERRADO.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                DialogResult confirmacion = MessageBox.Show(
                    "¿Seguro que deseas cerrar este periodo contable? Una vez cerrado no deberá modificarse.",
                    "Confirmar cierre de periodo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion != DialogResult.Yes)
                    return;

                int idUsuario = Convert.ToInt32(SesionActual.UsuarioActivo?.IdUsuario ?? 0);
                _periodoRepo.CerrarPeriodo(idPeriodo, idUsuario);

                MessageBox.Show(
                    "Periodo cerrado correctamente.",
                    "Periodo cerrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CargarPeriodos();
            }
            catch (Exception ex)
            {
                string rutaLog = ErrorLogger.Registrar(
                    ex,
                    "FrmPeriodosContables.btnCerrarPeriodo_Click",
                    SesionActual.UsuarioActivo?.Correo
                );

                MessageBox.Show(
                    $"No se pudo cerrar el periodo contable.\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog: {rutaLog}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarPeriodos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
