namespace AppDescuentoProductos.Clases;

public class ProductoGeneral : Producto
{
    public ProductoGeneral(string nombre, decimal precio) : base(nombre, precio) { }

    public override decimal CalcularDescuento()
    {
        return Precio * 0.95m; // 5%  de descuento 
    }
}
