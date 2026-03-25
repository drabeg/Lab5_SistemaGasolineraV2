using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace drabeg_Forms_21_03
{
    public partial class Form1 : Form
    {
        List<string> detalleProductos = new List<string>();
        double totalGeneral = 0;

        public Form1()
        {
            InitializeComponent();

            //Esto controla qué se ve al iniciar
            cbCombustible.Visible = true;
            cbAbarrote.Visible = false;

            // Agrego las opciones al ComboBox para el tipo de producto
            cbTipoProducto.Items.Add("Combustible");
            cbTipoProducto.Items.Add("Abarrote");

            cbTipoProducto.SelectedIndex = 0;

            // Para el combustible
            cbCombustible.Items.Add("Regular");
            cbCombustible.Items.Add("Premium");
            cbCombustible.Items.Add("Diésel");
            cbCombustible.Items.Add("Aceite");

            // Y para los abarrotes
            cbAbarrote.Items.Add("Galletas");
            cbAbarrote.Items.Add("Bebida");
            cbAbarrote.Items.Add("Aceite");
            cbAbarrote.Items.Add("Pan");
        }

        // Evento del botón Calcular
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifico que los campos estén llenos
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtApellido.Text) ||
                    string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                    string.IsNullOrWhiteSpace(txtNit.Text) ||
                    string.IsNullOrWhiteSpace(txtDireccion.Text) ||    
                    cbTipoProducto.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(txtCantidad.Text) ||
                    (cbTipoProducto.Text == "Combustible" && cbCombustible.SelectedIndex == -1) ||
                    (cbTipoProducto.Text == "Abarrote" && cbAbarrote.SelectedIndex == -1))
                {
                    MessageBox.Show("Complete todos los campos");
                    return;
                }

                // Creo el cliente
                Cliente cliente = new Cliente()
                {
                    Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text,
                    Telefono = txtTelefono.Text,
                    Nit = txtNit.Text,
                    Direccion = txtDireccion.Text
                };
                string tipoProducto = cbTipoProducto.SelectedItem.ToString();
                double cantidad = Convert.ToDouble(txtCantidad.Text);

                // Si es combustible, creo el objeto correspondiente y calculo la venta
                if (tipoProducto == "Combustible")
                {
                    if (cbCombustible.SelectedIndex == -1)
                    {
                        MessageBox.Show("Seleccione un combustible");
                        return;
                    }

                    Combustible combustible = new Combustible();
                    string tipo = cbCombustible.SelectedItem.ToString();

                    if (tipo == "Regular")
                    {
                        combustible.Tipo = "Regular";
                        combustible.Precio = 35.5;
                        combustible.Unidad = "Galón";
                    }
                    else if (tipo == "Premium")
                    {
                        combustible.Tipo = "Premium";
                        combustible.Precio = 37;
                        combustible.Unidad = "Galón";
                    }
                    else if (tipo == "Diésel")
                    {
                        combustible.Tipo = "Diésel";
                        combustible.Precio = 30;
                        combustible.Unidad = "Galón";
                    }

                    Venta venta = new Venta()
                    {
                        Cliente = cliente,
                        Combustible = combustible,
                        Cantidad = cantidad
                    };

                    double total = venta.CalcularTotal();

                    detalleProductos.Add(
                        "Producto: " + combustible.Tipo +
                        "\nCantidad: " + cantidad + " " + combustible.Unidad +
                        "\nPrecio: Q" + combustible.Precio +
                        "\nSubtotal: Q" + total +
                        "\n---------------------"
                    );

                    totalGeneral += total;
                }

                // Si es abarrote
                else if (tipoProducto == "Abarrote")
                {
                    if (cbAbarrote.SelectedIndex == -1)
                    {
                        MessageBox.Show("Seleccione un producto");
                        return;
                    }

                    string nombre = cbAbarrote.SelectedItem.ToString();
                    double precio = 0;

                    if (nombre == "Galletas") precio = 5;
                    else if (nombre == "Bebida") precio = 7;
                    else if (nombre == "Aceite") precio = 25;
                    else if (nombre == "Pan") precio = 3;

                    Abarrote producto = new Abarrote(nombre, precio);

                    double total = cantidad * producto.Precio;

                    detalleProductos.Add(
                        "Producto: " + producto.Nombre +
                        "\nCantidad: " + cantidad + " unidades" +
                        "\nPrecio: Q" + producto.Precio +
                        "\nSubtotal: Q" + total +
                        "\n---------------------"
                    );

                    totalGeneral += total;
                }
                txtResumen.Text = "====== FACTURA ======" +
                    "\nCliente: " + cliente.NombreCompleto() +
                    "\n---------------------\n" +
                    string.Join("\n", detalleProductos) +
                    "\nTOTAL GENERAL: Q" + totalGeneral +
                    "\nFecha: " + DateTime.Now;            }
            catch
            {
                MessageBox.Show("Error en los datos ingresados");
            }
        }



        // Botón limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtNit.Clear();
            txtDireccion.Clear();
            txtCantidad.Clear();

            cbCombustible.SelectedIndex = -1;
            txtResumen.Clear();

            txtNombre.Focus();
        }

        // Botón salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // Mostrar solo el ComboBox correspondiente al tipo de producto seleccionado
        private void cbTipoProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTipoProducto.Text == "Combustible")
            {
                cbCombustible.Visible = true;
                cbAbarrote.Visible = false;

                lblCantidad.Text = "Cantidad (Galones):";
            }
            else if (cbTipoProducto.Text == "Abarrote")
            {
                cbCombustible.Visible = false;
                cbAbarrote.Visible = true;

                lblCantidad.Text = "Cantidad (Unidades):";
            }
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            // Verifica si hay productos
            if (detalleProductos.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta");
                return;
            }

            // Mensaje final
            MessageBox.Show(txtResumen.Text, "FACTURA FINAL");
            MessageBox.Show("Compra finalizada correctamente");

            // Limpiar todo para nueva venta
            detalleProductos.Clear();
            totalGeneral = 0;

            txtResumen.Clear();

            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtNit.Clear();
            txtDireccion.Clear();
            txtCantidad.Clear();

            cbCombustible.SelectedIndex = -1;
            cbAbarrote.SelectedIndex = -1;
            cbTipoProducto.SelectedIndex = 0;

            txtNombre.Focus();
        }
    }
}
