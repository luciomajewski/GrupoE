#nullable enable
namespace GrupoE.RegistrarOrdenDePreparacion
{
    public partial class RegistrarOrdenDePreparacionForm : Form
    {
        private readonly RegistrarOrdenDePreparacionModelo modelo = new();

        public RegistrarOrdenDePreparacionForm()
        {
            InitializeComponent();
        }

        private void RegistrarOrdenDePreparacionForm_Load(object? sender, EventArgs e)
        {
            combodepo.DisplayMember = nameof(Deposito.Nombre);
            combodepo.Items.Clear();
            combodepo.Items.AddRange(modelo.Depositos.ToArray());

            comboprodretirar.DisplayMember = nameof(RegistrarOrdenDePreparacion.Producto.Nombre);
            comboprodretirar.Items.Clear();

            // Lista de clientes: queda elegido el que eligió el modelo al abrir la pantalla.
            combocliente.Items.Clear();
            combocliente.Items.AddRange(modelo.Clientes.ToArray());
            combocliente.SelectedItem = modelo.NombreCliente;

            datefecha.MinDate = modelo.FechaMinimaRetiro;
            datefecha.Value = modelo.FechaRetiro;

            radiomodalidad_CheckedChanged(sender, e);
        }

        private void combocliente_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string? mensaje = modelo.SeleccionarCliente(combocliente.SelectedItem as string);

            // Depósitos y productos del cliente elegido; la orden empieza de cero.
            combodepo.Items.Clear();
            combodepo.Items.AddRange(modelo.Depositos.ToArray());
            comboprodretirar.Items.Clear();
            listordenact.Items.Clear();

            if (mensaje != null)
            {
                MessageBox.Show(mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void combodepo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string? mensaje = modelo.SeleccionarDeposito(combodepo.SelectedItem as Deposito);

            comboprodretirar.Items.Clear();
            comboprodretirar.Items.AddRange(modelo.ProductosDisponibles.ToArray());
            listordenact.Items.Clear();

            if (mensaje != null)
            {
                MessageBox.Show(mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void radiomodalidad_CheckedChanged(object? sender, EventArgs e)
        {
            ModalidadEmpaquetado? modalidad = null;
            if (radiocerrado.Checked)
            {
                modalidad = ModalidadEmpaquetado.PaletCerrado;
            }
            else if (radiofullfilment.Checked)
            {
                modalidad = ModalidadEmpaquetado.Fullfilment;
            }

            string? mensaje = modelo.SeleccionarModalidad(modalidad);

            labdatosetiq.Visible = modelo.RequiereDatosEtiquetado;
            labnombre.Visible = modelo.RequiereDatosEtiquetado;
            textnombre.Visible = modelo.RequiereDatosEtiquetado;
            labdireccion.Visible = modelo.RequiereDatosEtiquetado;
            textdireccion.Visible = modelo.RequiereDatosEtiquetado;

            if (mensaje != null)
            {
                listordenact.Items.Clear();
                MessageBox.Show(mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnagregar_Click(object? sender, EventArgs e)
        {
            int? cantidad = int.TryParse(textcantretirar.Text, out int cantidadIngresada) ? cantidadIngresada : null;

            // Validaciones de datos: modalidad elegida, producto elegido y cantidad mayor a cero.
            if (!radiocerrado.Checked && !radiofullfilment.Checked)
            {
                MessageBox.Show("Error: seleccione una modalidad de empaquetado antes de agregar productos", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (combodepo.SelectedItem == null || comboprodretirar.SelectedItem == null || cantidad == null || cantidad <= 0)
            {
                MessageBox.Show("Error: seleccione un producto e ingrese una cantidad mayor a cero", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string? error = modelo.AgregarProducto(comboprodretirar.SelectedItem as Producto, cantidad);
            if (error != null)
            {
                MessageBox.Show(error, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            listordenact.Items.Clear();
            foreach (ItemOrden item in modelo.ItemsOrden)
            {
                listordenact.Items.Add(new ListViewItem(new[] { item.Producto.Sku, item.Producto.Nombre, $"{item.Cantidad} {modelo.UnidadDeCantidad}" }));
            }

            textcantretirar.Clear();
        }

        // Botón "Eliminar selección": quita de la orden solo el producto seleccionado.
        private void btneliminar_Click(object? sender, EventArgs e)
        {
            int indice = listordenact.SelectedIndices.Count > 0 ? listordenact.SelectedIndices[0] : -1;

            string? error = modelo.EliminarProducto(indice);
            if (error != null)
            {
                MessageBox.Show(error, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            listordenact.Items.RemoveAt(indice);
        }

        private void btnconfirmar_Click(object? sender, EventArgs e)
        {
            int? dni = int.TryParse(textDNI.Text, out int dniIngresado) ? dniIngresado : null;

            // Validaciones de datos: campos obligatorios completos y DNI de 7 u 8 dígitos.
            // Los datos de etiquetado son obligatorios solo si la modalidad los requiere (regla del modelo).
            bool faltanDatosEtiquetado = modelo.RequiereDatosEtiquetado
                && (string.IsNullOrWhiteSpace(textnombre.Text) || string.IsNullOrWhiteSpace(textdireccion.Text));

            if (combodepo.SelectedItem == null || (!radiocerrado.Checked && !radiofullfilment.Checked) || faltanDatosEtiquetado
                || string.IsNullOrWhiteSpace(textnomtrans.Text)
                || string.IsNullOrWhiteSpace(textDNI.Text)
                || string.IsNullOrWhiteSpace(textempresatrans.Text))
            {
                MessageBox.Show("Error: por favor rellene todos los campos antes de completar la orden", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (textDNI.Text.Length < 7 || textDNI.Text.Length > 8 || dni == null)
            {
                MessageBox.Show("Error: el DNI del transportista debe tener 7 u 8 dígitos", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            modelo.FechaRetiro = datefecha.Value;
            modelo.NombreDestinatario = textnombre.Text;
            modelo.DireccionDestino = textdireccion.Text;
            modelo.NombreTransportista = textnomtrans.Text;
            modelo.DniTransportista = dni;
            modelo.EmpresaTransportista = textempresatrans.Text;

            string? error = modelo.ValidarOrden();
            if (error != null)
            {
                MessageBox.Show(error, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (string mensaje in modelo.RegistrarOrden())
            {
                MessageBox.Show(mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            combodepo.SelectedIndex = -1;
            comboprodretirar.Items.Clear();
            comboprodretirar.SelectedIndex = -1;
            radiocerrado.Checked = false;
            radiofullfilment.Checked = false;
            textcantretirar.Clear();
            datefecha.Value = modelo.FechaRetiro;
            textnombre.Clear();
            textdireccion.Clear();
            textnomtrans.Clear();
            textDNI.Clear();
            textempresatrans.Clear();
        }

        private void btncancelar_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void textsolonumeros_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textsolonumeros_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox textBox)
            {
                return;
            }

            string filtrado = new string(textBox.Text.Where(char.IsDigit).ToArray());
            if (filtrado != textBox.Text)
            {
                textBox.Text = filtrado;
                textBox.SelectionStart = filtrado.Length;
            }
        }

        private void textsololetras_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !modelo.EsCaracterValidoParaNombre(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textsololetras_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox textBox)
            {
                return;
            }

            string filtrado = modelo.QuitarCaracteresInvalidosDeNombre(textBox.Text);
            if (filtrado != textBox.Text)
            {
                textBox.Text = filtrado;
                textBox.SelectionStart = filtrado.Length;
            }
        }
    }
}
