using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuCategorias
{
    private readonly CategoriaBLL _categoriaBLL;

    public MenuCategorias(CategoriaBLL categoriaBLL)
    {
        _categoriaBLL = categoriaBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE CATEGORÍAS =====");
            Console.WriteLine("1. Registrar categoría");
            Console.WriteLine("2. Listar categorías");
            Console.WriteLine("3. Buscar categoría");
            Console.WriteLine("4. Modificar categoría");
            Console.WriteLine("5. Desactivar categoría");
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
        Console.Write("Nombre de la categoría: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Descripción: ");
        string descripcion = Console.ReadLine() ?? "";

        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = descripcion
        };

        _categoriaBLL.Agregar(categoria);

        Console.WriteLine("Categoría registrada correctamente.");
    }

    private void Listar()
    {
        var categorias = _categoriaBLL.ObtenerTodos();

        if (categorias.Count == 0)
        {
            Console.WriteLine("No hay categorías registradas.");
            return;
        }

        foreach (var categoria in categorias)
        {
            Console.WriteLine(
                $"ID: {categoria.Id} | Nombre: {categoria.Nombre} | " +
                $"Descripción: {categoria.Descripcion}");
        }
    }

    private void Buscar()
    {
        Console.Write("ID de la categoría: ");
        int id = int.Parse(Console.ReadLine()!);

        var categoria = _categoriaBLL.ObtenerPorId(id);

        if (categoria == null)
        {
            Console.WriteLine("Categoría no encontrada.");
            return;
        }

        Console.WriteLine($"ID: {categoria.Id}");
        Console.WriteLine($"Nombre: {categoria.Nombre}");
        Console.WriteLine($"Descripción: {categoria.Descripcion}");
    }

    private void Modificar()
    {
        Console.Write("ID de la categoría: ");
        int id = int.Parse(Console.ReadLine()!);

        var categoria = _categoriaBLL.ObtenerPorId(id);

        if (categoria == null)
        {
            Console.WriteLine("Categoría no encontrada.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        categoria.Nombre = Console.ReadLine() ?? "";

        Console.Write("Nueva descripción: ");
        categoria.Descripcion = Console.ReadLine() ?? "";

        _categoriaBLL.Actualizar(categoria);

        Console.WriteLine("Categoría modificada correctamente.");
    }

    private void Eliminar()
    {
        Console.Write("ID de la categoría: ");
        int id = int.Parse(Console.ReadLine()!);

        _categoriaBLL.Eliminar(id);

        Console.WriteLine("Categoría desactivada correctamente.");
    }
}
