using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuConsumos
{
    private readonly ConsumoProductoBLL _consumoBLL;

    public MenuConsumos(ConsumoProductoBLL consumoBLL)
    {
        _consumoBLL = consumoBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE CONSUMOS =====");
            Console.WriteLine("1. Registrar consumo");
            Console.WriteLine("2. Listar consumos");
            Console.WriteLine("3. Eliminar consumo");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            try
            {
                switch (opcion)
                {
                    case 1:
                        Registrar();
                        break;
                    case 2:
                        Listar();
                        break;
                    case 3:
                        Eliminar();
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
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
        Console.Write("ID de la cita: ");
        int citaId = int.Parse(Console.ReadLine()!);

        Console.Write("ID del producto: ");
        int productoId = int.Parse(Console.ReadLine()!);

        Console.Write("Cantidad consumida: ");
        int cantidad = int.Parse(Console.ReadLine()!);

        var consumo = new ConsumoProducto
        {
            CitaId = citaId,
            ProductoId = productoId,
            Cantidad = cantidad
        };

        _consumoBLL.Agregar(consumo);

        Console.WriteLine("Consumo registrado correctamente.");
    }

    private void Listar()
    {
        var consumos = _consumoBLL.ObtenerTodos();

        if (consumos.Count == 0)
        {
            Console.WriteLine("No hay consumos registrados.");
            return;
        }

        Console.WriteLine("\n===== LISTA DE CONSUMOS =====");

        foreach (var consumo in consumos)
        {
            Console.WriteLine(
                $"ID: {consumo.Id} | Cita: {consumo.CitaId} | " +
                $"Producto: {consumo.ProductoId} | " +
                $"Cantidad: {consumo.Cantidad} | Fecha: {consumo.Fecha}");
        }
    }

    private void Eliminar()
    {
        Console.Write("ID del consumo que desea eliminar: ");
        int id = int.Parse(Console.ReadLine()!);

        _consumoBLL.Eliminar(id);

        Console.WriteLine("Consumo eliminado correctamente. El inventario fue actualizado.");
    }
}
