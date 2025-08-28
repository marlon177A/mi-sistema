using StreamingVentas.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace StreamingVentas
{
    public partial class UpdateClientForm : Form
    {
        private long? _clienteIdActual = null;

        // catálogo: nombre → precio sugerido
        private readonly Dictionary<string, decimal> _precios =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        public UpdateClientForm(long? clienteId = null)
        {
            InitializeComponent();
            Database.Init();
            _clienteIdActual = clienteId;

            this.Load += UpdateClientForm_Load;
            dgvResultados.CellDoubleClick += dgvResultados_CellDoubleClick;
            btnBuscar.Click += btnBuscar_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += btnCancelar_Click;

            if (btnQuitarPlataforma != null)
                btnQuitarPlataforma.Click += btnQuitarPlataforma_Click;
        }

        // ===== Helpers =====
        private static string N(string s) => (s ?? "").Trim();
        private static HashSet<string> HS(IEnumerable<string> xs) =>
            new HashSet<string>(xs.Select(N), StringComparer.OrdinalIgnoreCase);

        // ========== LOAD ==========
        private void UpdateClientForm_Load(object sender, EventArgs e)
        {
            CargarCatalogoPlataformas();
            PopularCheckedListDesdeCatalogo();

            clbPlataformas.CheckOnClick = true;
            clbPlataformas.ItemCheck += clbPlataformas_ItemCheck;

            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Minimum = 0;
            nudPrecio.Maximum = 1_000_000;

            if (_clienteIdActual != null)
                CargarCliente(_clienteIdActual.Value);
        }

        private void CargarCatalogoPlataformas()
        {
            _precios.Clear();

            DataTable cat = Database.GetPlataformasCatalog();
            foreach (DataRow r in cat.Rows)
            {
                string nombre = N(r["Nombre"]?.ToString());
                if (string.IsNullOrEmpty(nombre)) continue;

                decimal precio = 0m;
                if (r["PrecioSugerido"] != DBNull.Value)
                    decimal.TryParse(r["PrecioSugerido"].ToString(), out precio);

                if (!_precios.ContainsKey(nombre))
                    _precios.Add(nombre, Math.Max(0m, precio));
            }
        }

        private void PopularCheckedListDesdeCatalogo()
        {
            clbPlataformas.Items.Clear();

            foreach (var nombre in _precios.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
            {
                clbPlataformas.Items.Add(nombre, false);
            }
        }

        private void clbPlataformas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(RecalcularPrecio));
        }

        private void RecalcularPrecio()
        {
            decimal total = 0m;
            foreach (var item in clbPlataformas.CheckedItems.Cast<object>())
            {
                string nombre = item.ToString();
                if (_precios.TryGetValue(nombre, out var p))
                    total += p;
            }

            if (total < nudPrecio.Minimum) total = nudPrecio.Minimum;
            if (total > nudPrecio.Maximum) total = nudPrecio.Maximum;
            nudPrecio.Value = total;
        }

        // ========== BUSCAR ==========
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string q = txtBuscar.Text.Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                MessageBox.Show("Ingresa un texto para buscar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool porTelefono = rbTelefono.Checked;
            DataTable dt = Database.FindClientes(q, porTelefono);

            dgvResultados.DataSource = dt;

            if (dt.Rows.Count == 0)
                MessageBox.Show("No se encontraron clientes.", "Resultado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvResultados_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarSeleccionadoDeGrid();
        }

        private void CargarSeleccionadoDeGrid()
        {
            if (dgvResultados.CurrentRow == null) return;
            var cell = dgvResultados.CurrentRow.Cells["Id"];
            if (cell?.Value == null) return;

            if (long.TryParse(cell.Value.ToString(), out long id))
                CargarCliente(id);
        }

        // ========== CARGAR DETALLE ==========
        private void CargarCliente(long id)
        {
            var row = Database.GetClienteById(id);
            if (row == null)
            {
                MessageBox.Show("No se pudo cargar el cliente.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _clienteIdActual = id;

            txtNombre.Text = row["Nombre"]?.ToString() ?? "";
            txtTelefono.Text = row["Telefono"]?.ToString() ?? "";

            if (!decimal.TryParse(row["PrecioTotal"]?.ToString(), out decimal precio))
                precio = 0;
            nudPrecio.Value = Math.Max(nudPrecio.Minimum, Math.Min(nudPrecio.Maximum, precio));

            if (!DateTime.TryParse(row["FechaContratacion"]?.ToString(), out DateTime fC))
                fC = DateTime.Today;
            if (!DateTime.TryParse(row["FechaVencimiento"]?.ToString(), out DateTime fV))
                fV = DateTime.Today.AddMonths(1);
            dtpContratacion.Value = fC;
            dtpVencimiento.Value = fV;

            // Marca/demarca según suscripciones actuales
            CargarPlataformasCliente(id);
        }

        private void CargarPlataformasCliente(long clienteId)
        {
            // 1) Desmarcar todo
            for (int i = 0; i < clbPlataformas.Items.Count; i++)
                clbPlataformas.SetItemChecked(i, false);

            // 2) Obtener plataformas del cliente
            DataTable dtPlat = Database.GetPlataformasPorCliente(clienteId);
            var delCliente = dtPlat.AsEnumerable()
                                   .Select(r => N(r["Plataforma"]?.ToString()))
                                   .Where(n => !string.IsNullOrEmpty(n))
                                   .ToList();

            // 3) Asegurar que TODAS las del cliente existan en la lista,
            //    aunque no estén en el catálogo (pasa en tu caso)
            var existentes = HS(clbPlataformas.Items.Cast<object>().Select(o => N(o?.ToString())));
            foreach (var nombre in delCliente)
            {
                if (!existentes.Contains(nombre))
                {
                    clbPlataformas.Items.Add(nombre, true); // la agregamos y la marcamos
                    existentes.Add(nombre);
                }
            }

            // 4) Marcar las del cliente (las que ya estaban en el CLB)
            foreach (var nombre in delCliente)
            {
                int idx = clbPlataformas.FindStringExact(nombre);
                if (idx >= 0) clbPlataformas.SetItemChecked(idx, true);
            }

            RecalcularPrecio();
        }

        // ========== VALIDACIÓN ==========
        private bool ValidarDetalle()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Ingrese el nombre.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                errorProvider1.SetError(txtTelefono, "Ingrese el teléfono.");
                ok = false;
            }
            if (dtpVencimiento.Value.Date < dtpContratacion.Value.Date)
            {
                errorProvider1.SetError(dtpVencimiento, "La fecha de vencimiento no puede ser menor.");
                ok = false;
            }
            // Si quieres permitir cero plataformas, deja comentado:
            // if (clbPlataformas.CheckedItems.Count == 0) {
            //   errorProvider1.SetError(clbPlataformas, "Seleccione al menos una plataforma.");
            //   ok = false;
            // }
            return ok;
        }

        // ========== GUARDAR ==========
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_clienteIdActual == null)
            {
                MessageBox.Show("Selecciona un cliente (doble clic en los resultados).",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidarDetalle()) return;

            try
            {
                long id = _clienteIdActual.Value;

                // Datos base
                Database.UpdateCliente(
                    id,
                    txtNombre.Text.Trim(),
                    txtTelefono.Text.Trim(),
                    nudPrecio.Value,
                    dtpContratacion.Value.Date,
                    dtpVencimiento.Value.Date
                );

                // === Delta entre lo marcado y lo existente en BD ===
                var actuales = Database.GetPlataformasPorCliente(id);
                var actualesSet = HS(
                    actuales.AsEnumerable()
                            .Select(r => N(r["Plataforma"]?.ToString()))
                );

                // Recorrer TODOS los items del CheckedListBox
                for (int i = 0; i < clbPlataformas.Items.Count; i++)
                {
                    string nombre = N(clbPlataformas.Items[i]?.ToString());
                    bool marcado = clbPlataformas.GetItemChecked(i);

                    if (marcado && !actualesSet.Contains(nombre))
                    {
                        Database.InsertPlataformaIfNotExists(id, nombre);
                    }
                    else if (!marcado && actualesSet.Contains(nombre))
                    {
                        Database.DeletePlataformaCliente(id, nombre);
                    }
                }

                MessageBox.Show("Cliente actualizado.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // ========== QUITAR PLATAFORMA (opcional) ==========
        private void btnQuitarPlataforma_Click(object sender, EventArgs e)
        {
            if (_clienteIdActual == null)
            {
                MessageBox.Show("Selecciona un cliente primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (clbPlataformas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una plataforma para quitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string plataforma = N(clbPlataformas.SelectedItem.ToString());
            long clienteId = _clienteIdActual.Value;

            try
            {
                Database.DeletePlataformaCliente(clienteId, plataforma);
                MessageBox.Show("Plataforma eliminada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarPlataformasCliente(clienteId);   // refrescar checks
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar plataforma: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clbPlataformas_SelectedIndexChanged(object sender, EventArgs e)
        {
            // no-op
        }
    }
}
