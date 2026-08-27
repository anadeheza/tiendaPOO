using Microsoft.EntityFrameworkCore;
using Tienda;

Contexto.Db.Database.EnsureCreated();
Contexto.Descuentos = new CalculadorDeDescuentos(new List<IReglaDeDescuento>
{
    new ReglaDescuentoGolosinas(),
    new ReglaDescuentoPorMonto(),
});

var salir = false;
while (!salir)
{
    MostrarMenu();
    var opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            MenuCategorias();
            break;
        case "2":
            MenuProductos();
            break;
        case "3":
            MenuVentas();
            break;
        case "4":
            MenuDevoluciones();
            break;
        case "5":
            MenuTotalVendido();
            break;
        case "6":
            MenuRanking();
            break;
        case "0":
            salir = true;
            break;
        default:
            Console.WriteLine("Opcion invalida.");
            break;
    }
}

Contexto.Db.Dispose();

void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== Tienda ===");
    Console.WriteLine("1. Categorias (ABM)");
    Console.WriteLine("2. Productos (ABM)");
    Console.WriteLine("3. Registrar venta");
    Console.WriteLine("4. Registrar devolucion");
    Console.WriteLine("5. Total vendido entre fechas");
    Console.WriteLine("6. Ranking de productos");
    Console.WriteLine("0. Salir");
    Console.Write("Opcion: ");
}

void MenuCategorias()
{
    var volver = false;
    while (!volver)
    {
        Console.WriteLine();
        Console.WriteLine("=== Categorias ===");
        Console.WriteLine("1. Listar");
        Console.WriteLine("2. Crear");
        Console.WriteLine("3. Modificar");
        Console.WriteLine("4. Eliminar");
        Console.WriteLine("0. Volver");
        Console.Write("Opcion: ");
        var opcion = Console.ReadLine();

        try
        {
            switch (opcion)
            {
                case "1":
                    var categorias = Categoria.Listar();
                    foreach (var c in categorias)
                        Console.WriteLine($"{c.Id} - {c.Nombre} - {(c.Activa ? "Activa" : "Inactiva")}");
                    break;

                case "2":
                    Console.Write("Nombre: ");
                    var nombreNueva = Console.ReadLine() ?? string.Empty;
                    var creada = Categoria.Crear(nombreNueva);
                    Console.WriteLine($"Categoria creada con id {creada.Id}.");
                    break;

                case "3":
                    Console.Write("Id a modificar: ");
                    var idMod = int.Parse(Console.ReadLine() ?? "0");
                    var catMod = Contexto.Db.Categorias.Find(idMod);
                    if (catMod is null)
                    {
                        Console.WriteLine("No existe esa categoria.");
                        break;
                    }
                    Console.Write("Nuevo nombre: ");
                    var nuevoNombre = Console.ReadLine() ?? string.Empty;
                    catMod.Modificar(nuevoNombre);
                    Console.WriteLine("Categoria modificada.");
                    break;

                case "4":
                    Console.Write("Id a eliminar: ");
                    var idElim = int.Parse(Console.ReadLine() ?? "0");
                    var catElim = Contexto.Db.Categorias.Find(idElim);
                    if (catElim is null)
                    {
                        Console.WriteLine("No existe esa categoria.");
                        break;
                    }
                    catElim.Eliminar();
                    Console.WriteLine("Categoria eliminada.");
                    break;

                case "0":
                    volver = true;
                    break;

                default:
                    Console.WriteLine("Opcion invalida.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

void MenuProductos()
{
    var volver = false;
    while (!volver)
    {
        Console.WriteLine();
        Console.WriteLine("=== Productos ===");
        Console.WriteLine("1. Listar");
        Console.WriteLine("2. Crear");
        Console.WriteLine("3. Modificar");
        Console.WriteLine("4. Eliminar");
        Console.WriteLine("0. Volver");
        Console.Write("Opcion: ");
        var opcion = Console.ReadLine();
        try
        {
            switch (opcion)
            {
                case "1":
                    Console.Write("Filtrar por categoria id (enter para omitir): ");
                    var catTexto = Console.ReadLine();
                    int? catFiltro = string.IsNullOrWhiteSpace(catTexto) ? null : int.Parse(catTexto);

                    Console.Write("Filtrar por nombre (enter para omitir): ");
                    var nombreTexto = Console.ReadLine();
                    var nombreFiltro = string.IsNullOrWhiteSpace(nombreTexto) ? null : nombreTexto;

                    var productos = Producto.Listar(catFiltro, nombreFiltro);
                    foreach (var p in productos)
                        Console.WriteLine($"{p.Id} - {p.Nombre} - {p.Precio} - Stock: {p.Stock} - {(p.Activo ? "Activo" : "Inactivo")} - Categoria: {p.Categoria?.Nombre}");
                    break;

                case "2":
                    Console.Write("Nombre: ");
                    var nombreNuevo = Console.ReadLine() ?? string.Empty;
                    Console.Write("Precio: ");
                    var precioNuevo = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Stock: ");
                    var stockNuevo = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Id de categoria: ");
                    var idCategoriaNueva = int.Parse(Console.ReadLine() ?? "0");
                    var creado = Producto.Crear(nombreNuevo, precioNuevo, stockNuevo, idCategoriaNueva);
                    Console.WriteLine($"Producto creado con id {creado.Id}.");
                    break;

                case "3":
                    Console.Write("Id a modificar: ");
                    var idMod = int.Parse(Console.ReadLine() ?? "0");
                    var prodMod = Contexto.Db.Productos.Find(idMod);
                    if (prodMod is null)
                    {
                        Console.WriteLine("No existe ese producto.");
                        break;
                    }
                    Console.Write("Nuevo nombre: ");
                    var nuevoNombre = Console.ReadLine() ?? string.Empty;
                    Console.Write("Nuevo precio: ");
                    var nuevoPrecio = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Nuevo id de categoria: ");
                    var nuevaCategoriaId = int.Parse(Console.ReadLine() ?? "0");
                    prodMod.Modificar(nuevoNombre, nuevoPrecio, nuevaCategoriaId);
                    Console.WriteLine("Producto modificado.");
                    break;

                case "4":
                    Console.Write("Id a eliminar: ");
                    var idElim = int.Parse(Console.ReadLine() ?? "0");
                    var prodElim = Contexto.Db.Productos.Find(idElim);
                    if (prodElim is null)
                    {
                        Console.WriteLine("No existe ese producto.");
                        break;
                    }
                    prodElim.Eliminar();
                    Console.WriteLine("Producto eliminado.");
                    break;

                case "0":
                    volver = true;
                    break;

                default:
                    Console.WriteLine("Opcion invalida.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

void MenuVentas()
{
    Console.WriteLine();
    Console.WriteLine("=== Registrar venta ===");
    Console.Write("Cliente: ");
    var cliente = Console.ReadLine() ?? string.Empty;

    var items = new List<ItemVenta>();
    var agregarOtro = true;

    while (agregarOtro)
    {
        Console.Write("Id de producto: ");
        var productoId = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Cantidad: ");
        var cantidad = int.Parse(Console.ReadLine() ?? "0");

        items.Add(new ItemVenta { ProductoId = productoId, Cantidad = cantidad });

        Console.Write("Agregar otro producto? (s/n): ");
        var respuesta = Console.ReadLine();
        agregarOtro = respuesta?.Trim().ToLower() == "s";
    }

    try
    {
        var venta = Venta.Registrar(cliente, items);

        Console.WriteLine();
        Console.WriteLine($"--- Venta #{venta.Id} registrada ---");
        Console.WriteLine($"Cliente: {venta.Cliente}");
        Console.WriteLine($"Fecha: {venta.Fecha}");
        foreach (var item in venta.Items)
            Console.WriteLine($"  {item.Producto?.Nombre} x{item.Cantidad} = {item.PrecioUnitario * item.Cantidad}");
        Console.WriteLine($"Total bruto: {venta.TotalBruto}");
        Console.WriteLine($"Descuento: {venta.Descuento}");
        Console.WriteLine($"Total final: {venta.TotalFinal}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al registrar la venta: {ex.Message}");
    }
}

void MenuDevoluciones()
{
    Console.WriteLine();
    Console.WriteLine("=== Registrar devolucion ===");
    Console.Write("Id de venta: ");
    var ventaId = int.Parse(Console.ReadLine() ?? "0");

    var venta = Contexto.Db.Ventas
        .Include(v => v.Items)
        .ThenInclude(i => i.Producto)
        .FirstOrDefault(v => v.Id == ventaId);

    if (venta is null)
    {
        Console.WriteLine("No existe esa venta.");
        return;
    }

    Console.WriteLine($"Venta #{venta.Id} - Cliente: {venta.Cliente} - Fecha: {venta.Fecha}");
    foreach (var item in venta.Items)
        Console.WriteLine($"  Item #{item.Id} - {item.Producto?.Nombre} x{item.Cantidad} @ {item.PrecioUnitario}");

    var items = new List<ItemDevolucion>();
    var agregarOtro = true;

    while (agregarOtro)
    {
        Console.Write("Id de item de venta: ");
        var itemVentaId = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Cantidad a devolver: ");
        var cantidad = int.Parse(Console.ReadLine() ?? "0");

        items.Add(new ItemDevolucion { ItemVentaId = itemVentaId, Cantidad = cantidad });

        Console.Write("Agregar otro item? (s/n): ");
        var respuesta = Console.ReadLine();
        agregarOtro = respuesta?.Trim().ToLower() == "s";
    }

    try
    {
        var devolucion = Devolucion.Registrar(ventaId, items);

        Console.WriteLine();
        Console.WriteLine($"--- Devolucion #{devolucion.Id} registrada ---");
        Console.WriteLine($"Fecha: {devolucion.Fecha}");
        foreach (var item in devolucion.Items)
            Console.WriteLine($"  Item venta #{item.ItemVentaId} x{item.Cantidad}");
        Console.WriteLine($"Monto reintegrado: {devolucion.MontoReintegrado}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al registrar la devolucion: {ex.Message}");
    }
}

void MenuTotalVendido()
{
    Console.WriteLine();
    Console.WriteLine("=== Total vendido entre fechas ===");
    Console.Write("Desde (yyyy-MM-dd): ");
    var desde = DateTime.Parse(Console.ReadLine() ?? string.Empty);
    Console.Write("Hasta (yyyy-MM-dd): ");
    var hasta = DateTime.Parse(Console.ReadLine() ?? string.Empty);

    try
    {
        var total = ServicioDeReportes.TotalVendidoEntre(desde, hasta.Date.AddDays(1).AddTicks(-1));
        Console.WriteLine($"Total vendido (neto de devoluciones): {total}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

void MenuRanking()
{
    Console.WriteLine();
    Console.WriteLine("=== Ranking de productos ===");

    try
    {
        var ranking = ServicioDeReportes.RankingDeProductos();
        if (ranking.Count == 0)
        {
            Console.WriteLine("No hay ventas registradas.");
            return;
        }

        var posicion = 1;
        foreach (var (producto, unidades) in ranking)
        {
            Console.WriteLine($"{posicion}. {producto} - {unidades} unidades");
            posicion++;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}