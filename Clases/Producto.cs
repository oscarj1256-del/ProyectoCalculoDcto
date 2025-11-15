namespace AppDescuentoProductos.Clases
{
    // Clase base abstracta para todos los productos
    public abstract class Producto
    {
        public string Nombre { get; private set; }
        public decimal Precio { get; private set; }

        protected Producto(string nombre, decimal precio)
        {
            Nombre = nombre;
            Precio = precio;
        }

        // Cada tipo de producto definirá su propia lógica de descuento
        public abstract decimal CalcularDescuento();
    }
}
