using Microsoft.EntityFrameworkCore;

namespace Tienda;

public class Devolucion
{
    public int Id { get; set; }

    public Venta? Venta { get; set; }

    public DateTime Fecha { get; set; }
    public decimal MontoReintegrado { get; set; }

    public List<ItemDevolucion> Items { get; set; } = new();

    public static Devolucion Registrar(int ventaId, List<ItemDevolucion> items)
    {
        if(items == null || items.Count == 0)
            throw new ArgumentException("La lista de items no puede estar vacía.");

        var venta = Contexto.Db.Ventas
            .Include(v => v.Items)
            .Include(v => v.Devoluciones).ThenInclude(d => d.Items)
            .FirstOrDefault(v => v.Id == ventaId);

        if(venta is null)
            throw new ArgumentException($"La venta {ventaId} no existe.");
    
        var itemsVenta = new Dictionary<int, ItemVenta>();

        foreach( var item in items )
        {
            if(item.Cantidad <= 0)
                throw new ArgumentException("La cantidad de items a devolver debe ser mayor a cero.");

            var itemVenta = venta.Items.FirstOrDefault(iv => iv.Id == item.ItemVentaId);
            if(itemVenta is null)
                throw new ArgumentException($"El item de venta {item.ItemVentaId} no existe en la venta {ventaId}.");

            var yaDevuelto = venta.Devoluciones
                .SelectMany(d => d.Items)
                .Where(d => d.ItemVentaId == item.ItemVentaId)
                .Sum(d => d.Cantidad);

            if (yaDevuelto + item.Cantidad > itemVenta.Cantidad)
                throw new ArgumentException($"No se puede devolver más de lo comprado para el item de venta {item.ItemVentaId}. Cantidad comprada: {itemVenta.Cantidad}, cantidad ya devuelta: {yaDevuelto}, cantidad a devolver: {item.Cantidad}.");

            itemsVenta[item.ItemVentaId] = itemVenta;
        }

        var devolucion = new Devolucion
        {
            Venta = venta,
            Fecha = Contexto.Reloj.Ahora,
        };

        decimal monto = 0m;

        foreach (var item in items)
        {
            var itemVenta = itemsVenta[item.ItemVentaId];

            item.ItemVenta = itemVenta;
            devolucion.Items.Add(item);

            itemVenta.Producto!.Stock += item.Cantidad;
            monto += item.Cantidad * itemVenta.PrecioUnitario;
        }
        devolucion.MontoReintegrado = Math.Round(monto, 2);

        Contexto.Db.Devoluciones.Add(devolucion);
        Contexto.Db.SaveChanges();
                return devolucion;
    }
}
