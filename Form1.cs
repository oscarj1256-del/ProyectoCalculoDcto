using System;
using System.Windows.Forms;
using AppDescuentoProductos.Clases;


namespace AppDescuentoProductos
{
    public partial class Form1 : Form


    {
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // Se ejecuta cuando el formulario termina de cargar.
            // Aquí llenamos el ComboBox con los tipos de producto.
            cmbTipo.Items.Add("Tecnología");
            cmbTipo.Items.Add("Alimento");
            cmbTipo.Items.Add("General");
            cmbTipo.SelectedIndex = 0;
        }

        // botón Calcular
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string? tipo = cmbTipo.SelectedItem?.ToString();

            if (tipo is null)
            {
                MessageBox.Show("Seleccione un tipo de producto.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal precio;

            // Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese el nombre del producto.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio válido mayor que cero.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Producto producto;

            switch (tipo)
            {
                case "Tecnología":
                    producto = new Tecnologia(nombre, precio);
                    break;
                case "Alimento":
                    producto = new Alimento(nombre, precio);
                    break;
                default:
                    producto = new ProductoGeneral(nombre, precio);
                    break;
            }

            decimal precioFinal = producto.CalcularDescuento();

            // Mostrar resultado en MessageBox
            MessageBox.Show(
                $"Producto: {producto.Nombre}\n" +
                $"SubTotal: {producto.Precio:C}\n" +
                $"% Descuento: {((producto.Precio - precioFinal) / producto.Precio) * 100:F2}%\n" +
                $"Precio con descuento: {precioFinal:C}",
                "Resultado del cálculo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    // Clase interna para tipo "General"
    public class ProductoGeneral : Producto
    {
        public ProductoGeneral(string nombre, decimal precio) : base(nombre, precio) { }

        public override decimal CalcularDescuento()
        {
            return Precio * 0.95m; // 5%  de descuento 
        }
    }
}
