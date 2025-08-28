using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using StreamingVentas.Data;

namespace StreamingVentas
{
    public partial class AddClientForm : Form
    {
        // Diccionario: Plataforma -> PrecioSugerido (nullable)
        private Dictionary<string, decimal> _precios = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        public AddClientForm()
        {
            InitializeComponent();
            Database.Init(); // asegura BD/Tablas
        }

        // ==============  EVENTOS  ==============

        private void AddClientForm_Load(object sender, EventArgs e)
        {
            chkAutoPrecio.Checked = true;

            try
            {
                // Carga catálogo y llena diccionario de precios
                CargarCatalogoPlataformas();

                // Llena CheckedListBox con los nombres
                clbPlataformas.Items.Clear();
                foreach (var nombre in _precios.Keys.OrderBy(x => x))
                    clbPlataformas.Items.Add(nombre);

                // Si por alguna razón no hay catálogo, deja una lista básica de respaldo
                if (clbPlataformas.Items.Count == 0)
                {
                    var basicas = new[] { "Netflix", "HBO Max", "Disney+", "Prime Video",
                                          "Paramount+", "Star+", "Spotify", "YouTube Premium" };
                    foreach (var n in basicas)
                    {
                        clbPlataformas.Items.Add(n);
                        if (!_precios.ContainsKey(n)) _precios[n] = 0m;
                    }
                }

                // Hook para recálculo automático cada vez que marques/desmarques
                clbPlataformas.ItemCheck += clbPlataformas_ItemCheck;

                // Valores por defecto
                dtpContratacion.Value = DateTime.Today;
                dtpVencimiento.Value = DateTime.Today.AddMonths(1);

                nudPrecio.DecimalPlaces = 2;
                nudPrecio.Minimum = 0;
                nudPrecio.Maximum = 1_000_000;

                // Inicializa el precio (por si ya hay algo marcado)
                RecalcularPrecio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las plataformas: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Carga catálogo a _precios: si PrecioSugerido es NULL => 0
        private void CargarCatalogoPlataformas()
        {
            _precios.Clear();
            DataTable cat = Database.GetPlataformasCatalog();
            foreach (DataRow r in cat.Rows)
            {
                string nombre = r["Nombre"].ToString();
                decimal precio = 0m;
                if (r["PrecioSugerido"] != DBNull.Value)
                    decimal.TryParse(r["PrecioSugerido"].ToString(), out precio);

                if (!_precios.ContainsKey(nombre))
                    _precios.Add(nombre, Math.Max(0m, precio));
            }
        }

        // Evento de marcado/desmarcado — usamos BeginInvoke para calcular con el estado actualizado
        private void clbPlataformas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Espera a que el check visual se aplique y luego recalcula
            BeginInvoke(new Action(RecalcularPrecio));
        }

        // Suma precios sugeridos de las plataformas marcadas
        private void RecalcularPrecio()
        {
            if (!chkAutoPrecio.Checked)
                return; // el usuario desactivó el cálculo automático, no tocar el precio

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

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // ==============  VALIDACIÓN  ==============

        private bool Validar()
        {
            bool ok = true;
            errorProvider1.Clear();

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

            if (clbPlataformas.CheckedItems.Count == 0)
            {
                errorProvider1.SetError(clbPlataformas, "Seleccione al menos una plataforma.");
                ok = false;
            }

            if (dtpVencimiento.Value.Date < dtpContratacion.Value.Date)
            {
                errorProvider1.SetError(dtpVencimiento, "La fecha de vencimiento no puede ser menor que la de contratación.");
                ok = false;
            }

            return ok;
        }

        // ==============  GUARDAR  ==============

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (!Validar()) return;

            try
            {
                string nombre = txtNombre.Text.Trim();
                string telefono = txtTelefono.Text.Trim();
                decimal precio = nudPrecio.Value; // ya viene calculado (editable)
                DateTime fContr = dtpContratacion.Value.Date;
                DateTime fVenc = dtpVencimiento.Value.Date;

                // Inserta cliente
                long clienteId = Database.InsertCliente(nombre, telefono, precio, fContr, fVenc);

                // Inserta plataformas seleccionadas
                foreach (var item in clbPlataformas.CheckedItems.Cast<object>())
                {
                    Database.InsertPlataforma(clienteId, item.ToString());
                }

                MessageBox.Show("Cliente guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkAutoPrecio_CheckedChanged(object sender, EventArgs e)
        {

        }





        //private void clbPlataformas_SelectedIndexChanged(object sender, EventArgs e)
        //  {

        //   }
    }
}
