namespace AppDescuentoProductos.Clases
{
    public class Alimento : Producto
    {
        public Alimento(string nombre, decimal precio)
            : base(nombre, precio)
        {
        }

        public override decimal CalcularDescuento()
        {
            // 2% de descuento
            return Precio * 0.98m;
        }
    }
}
