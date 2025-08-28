using System;
using System.Data;
using System.Windows.Forms;
using StreamingVentas.Data;

namespace StreamingVentas
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        // ====== CARGA INICIAL ======
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Asegura BD y tablas (por si entras directo)
            Database.Init();
            ConfigurarGrid();
            CargarClientes();
        }

        private void ConfigurarGrid()
        {
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void CargarClientes()
        {
            try
            {
                DataTable dt = Database.GetClientesConPlataformas();
                dgvClientes.DataSource = dt;

                // Formatos
                if (dgvClientes.Columns["PrecioTotal"] != null)
                    dgvClientes.Columns["PrecioTotal"].DefaultCellStyle.Format = "C2";

                if (dgvClientes.Columns["FechaContratacion"] != null)
                    dgvClientes.Columns["FechaContratacion"].DefaultCellStyle.Format = "yyyy-MM-dd";

                if (dgvClientes.Columns["FechaVencimiento"] != null)
                    dgvClientes.Columns["FechaVencimiento"].DefaultCellStyle.Format = "yyyy-MM-dd";

                dgvClientes.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== UTILIDAD: ID seleccionado ======
        private long? GetSelectedClienteId()
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.Index < 0)
                return null;

            var cell = dgvClientes.CurrentRow.Cells["Id"];
            if (cell == null || cell.Value == null || cell.Value == DBNull.Value)
                return null;

            return long.TryParse(cell.Value.ToString(), out long id) ? id : (long?)null;
        }

        // ====== BOTONES ======

        // Añadir cliente
        private void btnAddCliente_Click(object sender, EventArgs e)
        {
            using (var f = new AddClientForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                    CargarClientes();
            }
        }

        // Actualizar cliente:
        // - Si hay fila seleccionada, abre UpdateClientForm precargado con ese Id
        // - Si no hay selección, abre en modo buscador
        private void btnUpdateCliente_Click(object sender, EventArgs e)
        {
            var id = GetSelectedClienteId();

            if (id.HasValue)
            {
                using (var f = new UpdateClientForm(id))
                {
                    if (f.ShowDialog() == DialogResult.OK)
                        CargarClientes();
                }
            }
            else
            {
                using (var f = new UpdateClientForm()) // buscador
                {
                    if (f.ShowDialog() == DialogResult.OK)
                        CargarClientes();
                }
            }
        }

        // Eliminar cliente
        private void btnDeleteCliente_Click(object sender, EventArgs e)
        {
            var id = GetSelectedClienteId();
            if (id == null)
            {
                MessageBox.Show("Selecciona un cliente en la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var r = MessageBox.Show("¿Seguro que deseas eliminar este cliente? Esta acción no se puede deshacer.",
                                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (r != DialogResult.Yes) return;

            try
            {
                Database.DeleteCliente(id.Value); // ON DELETE CASCADE borra plataformas
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Añadir producto (catálogo de plataformas) — placeholder
        private void btnAddProducto_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gestión de plataformas (catálogo) — pendiente. Por ahora se eligen en los formularios.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Refrescar
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarClientes();
        }

        // Doble clic en fila => editar
        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var id = GetSelectedClienteId();
            if (id == null) return;

            using (var f = new UpdateClientForm(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    CargarClientes();
            }
        }
    }
}

