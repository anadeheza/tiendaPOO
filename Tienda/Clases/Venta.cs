namespace Tienda;

public class Venta
{
    public int Id { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal TotalBruto { get; set; }
    public decimal Descuento { get; set; }
    public decimal TotalFinal { get; set; }

    public List<ItemVenta> Items { get; set; } = new();
    public List<Devolucion> Devoluciones { get; set; } = new();

    public static Venta Registrar(string cliente, List<ItemVenta> items)
    {
        if(items == null || items.Count == 0)
        {
            throw new ArgumentException("La venta debe tener al menos un item.");
        }

        var productos = new Dictionary<int, Producto>();
        var canttidadProducto = new Dictionary<int, int>();

        foreach (var item in items)
        {
            if(item.Cantidad <= 0)
                throw new ArgumentException("La cantidad del producto debe ser mayor a cero.");

            var producto = Contexto.Db.Productos.Find(item.ProductoId);
            if (producto is null)
                throw new ArgumentException($"el producto {item.ProductoId} no existe");

            if(!producto.Activo)
                throw new ArgumentException($"el producto {producto.Nombre} esta inactivo");
            
            productos[item.ProductoId] = producto;
            canttidadProducto[item.ProductoId] = canttidadProducto.GetValueOrDefault(item.ProductoId) + item.Cantidad;
        }

        foreach(var (productoId, cantidad) in canttidadProducto)
        {
            var producto = productos[productoId];
            if (producto.Stock < cantidad)
                throw new ArgumentException($"no hay suficiente stock del producto {producto.Nombre}. Disponible: {producto.Stock}, pedido: {cantidad}.");
        }

        var venta = new Venta
        {
            Cliente = cliente,
            Fecha = Contexto.Reloj.Ahora,
        };

        foreach (var item in items)
        {
            var producto = productos[item.ProductoId];

            item.Producto = producto;
            item.PrecioUnitario = producto.Precio;
            venta.Items.Add(item);

            producto.Stock -= item.Cantidad;
        }

        venta.TotalBruto = venta.Items.Sum(i => i.PrecioUnitario * i.Cantidad);

        var descuento = Contexto.Descuentos.CalcularDescuentoTotal(venta, venta.TotalBruto);
        venta.Descuento = descuento;
        venta.TotalFinal = Math.Round(venta.TotalBruto - descuento, 2);

        Contexto.Db.Ventas.Add(venta);
        Contexto.Db.SaveChanges();

        return venta;
    }
}
