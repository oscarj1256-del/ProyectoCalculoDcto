namespace AppDescuentoProductos.Clases
{
    public class Tecnologia : Producto
    {
        public Tecnologia(string nombre, decimal precio)
            : base(nombre, precio)
        {
        }

        public override decimal CalcularDescuento()
        {
            // 10% de descuento
            return Precio * 0.90m;
        }
    }
}
