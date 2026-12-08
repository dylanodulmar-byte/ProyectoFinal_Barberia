
using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuProductos
{
    private readonly ProductoBLL _productoBLL;
    private readonly CategoriaBLL _categoriaBLL;

    public MenuProductos(ProductoBLL productoBLL, CategoriaBLL categoriaBLL)
    {
        _productoBLL = productoBLL;
        _categoriaBLL = categoriaBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE PRODUCTOS =====");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Buscar producto");
            Console.WriteLine("4. Modificar producto");
            Console.WriteLine("5. Desactivar producto");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            try
            {
                switch (opcion)
                {
                    case 1: Registrar(); break;
                    case 2: Listar(); break;
                    case 3: Buscar(); break;
                    case 4: Modificar(); break;
                    case 5: Eliminar(); break;
                    case 0: break;
                    default: Console.WriteLine("Opción no válida."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

        } while (opcion != 0);
    }

    private void Registrar()
    {
        var producto = LeerDatos();

        _productoBLL.Agregar(producto);

        Console.WriteLine("Producto registrado correctamente.");
    }

    private void Listar()
    {
        var productos = _productoBLL.ObtenerTodos();

        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        foreach (var p in productos)
        {
            Console.WriteLine(
                $"ID: {p.Id} | Nombre: {p.Nombre} | " +
                $"Categoría ID: {p.CategoriaId} | Cantidad: {p.Cantidad} | " +
                $"Compra: {p.PrecioCompra:C} | Venta: {p.PrecioVenta:C} | " +
                $"Stock mínimo: {p.StockMinimo}");
        }
    }

    private void Buscar()
    {
        Console.Write("ID del producto: ");
        int id = int.Parse(Console.ReadLine()!);

        var producto = _productoBLL.ObtenerPorId(id);

        if (producto == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        Console.WriteLine($"ID: {producto.Id} | Nombre: {producto.Nombre}");
        Console.WriteLine($"Categoría ID: {producto.CategoriaId}");
        Console.WriteLine($"Cantidad: {producto.Cantidad}");
        Console.WriteLine($"Precio de compra: {producto.PrecioCompra:C}");
        Console.WriteLine($"Precio de venta: {producto.PrecioVenta:C}");
        Console.WriteLine($"Stock mínimo: {producto.StockMinimo}");
    }

    private void Modificar()
    {
        Console.Write("ID del producto: ");
        int id = int.Parse(Console.ReadLine()!);

        var producto = _productoBLL.ObtenerPorId(id);

        if (producto == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        var datos = LeerDatos();

        producto.Nombre = datos.Nombre;
        producto.Descripcion = datos.Descripcion;
        producto.Cantidad = datos.Cantidad;
        producto.PrecioCompra = datos.PrecioCompra;
        producto.PrecioVenta = datos.PrecioVenta;
        producto.StockMinimo = datos.StockMinimo;
        producto.CategoriaId = datos.CategoriaId;

        _productoBLL.Actualizar(producto);

        Console.WriteLine("Producto modificado correctamente.");
    }

    private void Eliminar()
    {
        Console.Write("ID del producto: ");
        int id = int.Parse(Console.ReadLine()!);

        _productoBLL.Eliminar(id);

        Console.WriteLine("Producto desactivado correctamente.");
    }

    private Producto LeerDatos()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Descripción: ");
        string descripcion = Console.ReadLine() ?? "";

        Console.WriteLine("\nCategorías disponibles:");

        var categorias = _categoriaBLL.ObtenerTodos();

        if (categorias.Count == 0)
            throw new ArgumentException("Primero debe registrar una categoría.");

        foreach (var categoria in categorias)
        {
            Console.WriteLine($"{categoria.Id}. {categoria.Nombre}");
        }

        Console.Write("Seleccione el ID de la categoría: ");
        int categoriaId = int.Parse(Console.ReadLine()!);

        if (!_categoriaBLL.ObtenerTodos().Any(c => c.Id == categoriaId))
            throw new ArgumentException("La categoría seleccionada no existe o está inactiva.");

        Console.Write("Cantidad inicial: ");
        int cantidad = int.Parse(Console.ReadLine()!);

        Console.Write("Precio de compra: ");
        decimal compra = decimal.Parse(Console.ReadLine()!);

        Console.Write("Precio de venta: ");
        decimal venta = decimal.Parse(Console.ReadLine()!);

        Console.Write("Stock mínimo: ");
        int minimo = int.Parse(Console.ReadLine()!);

        return new Producto
        {
            Nombre = nombre,
            Descripcion = descripcion,
            CategoriaId = categoriaId,
            Cantidad = cantidad,
            PrecioCompra = compra,
            PrecioVenta = venta,
            StockMinimo = minimo
        };
    }
}

