
using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuServicios
{
    private readonly ServicioBLL _servicioBLL;

    public MenuServicios(ServicioBLL servicioBLL)
    {
        _servicioBLL = servicioBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE SERVICIOS =====");
            Console.WriteLine("1. Registrar servicio");
            Console.WriteLine("2. Listar servicios");
            Console.WriteLine("3. Buscar servicio por ID");
            Console.WriteLine("4. Modificar servicio");
            Console.WriteLine("5. Desactivar servicio");
            Console.WriteLine("0. Volver");
            Console.Write("Seleccione una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    Registrar();
                    break;
                case 2:
                    Listar();
                    break;
                case 3:
                    Buscar();
                    break;
                case 4:
                    Modificar();
                    break;
                case 5:
                    Desactivar();
                    break;
                case 0:
                    Console.WriteLine("Volviendo al menú principal...");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 0);
    }

    private void Registrar()
    {
        try
        {
            var servicio = new Servicio();

            Console.Write("Nombre: ");
            servicio.Nombre = Console.ReadLine() ?? "";

            Console.Write("Descripción: ");
            servicio.Descripcion = Console.ReadLine() ?? "";

            Console.Write("Precio: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
            {
                Console.WriteLine("Precio no válido.");
                return;
            }

            servicio.Precio = precio;

            Console.Write("Duración en minutos: ");
            if (!int.TryParse(Console.ReadLine(), out int duracion))
            {
                Console.WriteLine("Duración no válida.");
                return;
            }

            servicio.DuracionMinutos = duracion;

            _servicioBLL.Agregar(servicio);

            Console.WriteLine("Servicio registrado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Listar()
    {
        var servicios = _servicioBLL.ObtenerTodos();

        Console.WriteLine("\n--- LISTA DE SERVICIOS ---");

        foreach (var servicio in servicios)
        {
            Console.WriteLine($"ID: {servicio.Id} | Nombre: {servicio.Nombre} | Precio: {servicio.Precio} | Duración: {servicio.DuracionMinutos} minutos");
        }

        if (servicios.Count == 0)
            Console.WriteLine("No hay servicios registrados.");
    }

    private void Buscar()
    {
        Console.Write("Introduzca el ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var servicio = _servicioBLL.ObtenerPorId(id);

        if (servicio == null)
        {
            Console.WriteLine("Servicio no encontrado.");
            return;
        }

        Console.WriteLine($"Nombre: {servicio.Nombre}");
        Console.WriteLine($"Descripción: {servicio.Descripcion}");
        Console.WriteLine($"Precio: {servicio.Precio}");
        Console.WriteLine($"Duración: {servicio.DuracionMinutos} minutos");
    }

    private void Modificar()
    {
        Console.Write("ID del servicio: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var servicio = _servicioBLL.ObtenerPorId(id);

        if (servicio == null)
        {
            Console.WriteLine("Servicio no encontrado.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        servicio.Nombre = Console.ReadLine() ?? "";

        Console.Write("Nueva descripción: ");
        servicio.Descripcion = Console.ReadLine() ?? "";

        Console.Write("Nuevo precio: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
        {
            Console.WriteLine("Precio no válido.");
            return;
        }

        servicio.Precio = precio;

        Console.Write("Nueva duración en minutos: ");
        if (!int.TryParse(Console.ReadLine(), out int duracion))
        {
            Console.WriteLine("Duración no válida.");
            return;
        }

        servicio.DuracionMinutos = duracion;

        try
        {
            _servicioBLL.Actualizar(servicio);
            Console.WriteLine("Servicio modificado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Desactivar()
    {
        Console.Write("ID del servicio que desea desactivar: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        try
        {
            _servicioBLL.Eliminar(id);
            Console.WriteLine("Operación realizada.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
