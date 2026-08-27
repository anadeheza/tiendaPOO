using Microsoft.EntityFrameworkCore;

namespace Tienda;

public static class ServicioDeReportes
{
    public static decimal TotalVendidoEntre(DateTime desde, DateTime hasta)
    {
        var ventas = Contexto.Db.Ventas
            .Include(v => v.Devoluciones)
            .Where(v => v.Fecha >= desde && v.Fecha <= hasta)
            .ToList();

        decimal totalVendido = 0m;

        foreach (var venta in ventas)
        {
            var devuelto = venta.Devoluciones.Sum(d => d.MontoReintegrado);
            totalVendido += venta.TotalFinal - devuelto;
        }

        return Math.Round(totalVendido, 2);
    }

    public static List<(string Producto, int UnidadesVendidas)> RankingDeProductos()
    {
        var itemsVenta = Contexto.Db.ItemsVenta
            .Include(iv => iv.Producto)
            .ToList();

        var unidadesProducto = new Dictionary<string, int>();

        foreach (var item in itemsVenta)
        {
            var devuelto = Contexto.Db.ItemsDevolucion
                .Where(id => id.ItemVentaId == item.Id)
                .Sum(id => id.Cantidad);

            var netas = item.Cantidad - devuelto;

            var nombreProducto = item.Producto?.Nombre ?? "(Desconocido)";
            unidadesProducto[nombreProducto] = unidadesProducto.GetValueOrDefault(nombreProducto) + netas;


        }

        return unidadesProducto
            .Select(kv => (Producto: kv.Key, UnidadesVendidas: kv.Value))
            .OrderByDescending(r => r.UnidadesVendidas)
            .ToList();
    }
}
