
using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;
using System.Globalization;

namespace Barberia.UI.Menu;

public class MenuCitas
{
    private readonly CitaBLL _citaBLL;

    public MenuCitas(CitaBLL citaBLL)
    {
        _citaBLL = citaBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE CITAS =====");
            Console.WriteLine("1. Registrar cita");
            Console.WriteLine("2. Listar citas");
            Console.WriteLine("3. Buscar cita por ID");
            Console.WriteLine("4. Modificar cita");
            Console.WriteLine("5. Cancelar cita");
            Console.WriteLine("6. Marcar cita como completada");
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
                    Cancelar();
                    break;case 6:
    Completar();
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
            var cita = new Cita();

            Console.Write("ID del cliente: ");
            if (!int.TryParse(Console.ReadLine(), out int clienteId))
            {
                Console.WriteLine("ID de cliente no válido.");
                return;
            }

            cita.ClienteId = clienteId;

            Console.Write("ID del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int empleadoId))
            {
                Console.WriteLine("ID de empleado no válido.");
                return;
            }

            cita.EmpleadoId = empleadoId;

            Console.Write("ID del servicio: ");
            if (!int.TryParse(Console.ReadLine(), out int servicioId))
            {
                Console.WriteLine("ID de servicio no válido.");
                return;
            }

            cita.ServicioId = servicioId;

            Console.Write("Fecha y hora (dd/MM/yyyy HH:mm): ");
            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha))
            {
                Console.WriteLine("Fecha no válida.");
                return;
            }

            cita.FechaHora = fecha;

            _citaBLL.Agregar(cita);

            Console.WriteLine("Cita registrada correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Listar()
    {
        var citas = _citaBLL.ObtenerTodas();

        Console.WriteLine("\n--- LISTA DE CITAS ---");

        foreach (var cita in citas)
        {
            Console.WriteLine(
                $"ID: {cita.Id} | Cliente: {cita.ClienteId} | Empleado: {cita.EmpleadoId} | Servicio: {cita.ServicioId} | Fecha: {cita.FechaHora:dd/MM/yyyy HH:mm} | Estado: {cita.Estado} | Precio: {cita.Precio}");
        }

        if (citas.Count == 0)
            Console.WriteLine("No hay citas registradas.");
    }

    private void Buscar()
    {
        Console.Write("Introduzca el ID de la cita: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var cita = _citaBLL.ObtenerPorId(id);

        if (cita == null)
        {
            Console.WriteLine("Cita no encontrada.");
            return;
        }

        MostrarDatos(cita);
    }

    private void Modificar()
    {
        Console.Write("ID de la cita: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var cita = _citaBLL.ObtenerPorId(id);

        if (cita == null)
        {
            Console.WriteLine("Cita no encontrada.");
            return;
        }

        try
        {
            Console.Write("Nuevo ID del cliente: ");
            if (!int.TryParse(Console.ReadLine(), out int clienteId))
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            cita.ClienteId = clienteId;

            Console.Write("Nuevo ID del empleado: ");
            if (!int.TryParse(Console.ReadLine(), out int empleadoId))
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            cita.EmpleadoId = empleadoId;

            Console.Write("Nuevo ID del servicio: ");
            if (!int.TryParse(Console.ReadLine(), out int servicioId))
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            cita.ServicioId = servicioId;

            Console.Write("Nueva fecha y hora (dd/MM/yyyy HH:mm): ");
            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha))
            {
                Console.WriteLine("Fecha no válida.");
                return;
            }

            cita.FechaHora = fecha;

            _citaBLL.Actualizar(cita);

            Console.WriteLine("Cita modificada correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Cancelar()
    {
        Console.Write("ID de la cita que desea cancelar: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        try
        {
            var cita = _citaBLL.ObtenerPorId(id);

            if (cita == null)
            {
                Console.WriteLine("Cita no encontrada.");
                return;
            }

            cita.Estado = "Cancelada";
            _citaBLL.Actualizar(cita);

            Console.WriteLine("Cita cancelada correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
private void Completar()
{
    Console.Write("ID de la cita que desea completar: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no válido.");
        return;
    }

    try
    {
        var cita = _citaBLL.ObtenerPorId(id);

        if (cita == null)
        {
            Console.WriteLine("Cita no encontrada.");
            return;
        }

        if (cita.Estado == "Cancelada")
        {
            Console.WriteLine("No se puede completar una cita cancelada.");
            return;
        }

        cita.Estado = "Completada";
        _citaBLL.Actualizar(cita);

        Console.WriteLine("Cita marcada como completada correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}
    private void MostrarDatos(Cita cita)
    {
        Console.WriteLine($"ID: {cita.Id}");
        Console.WriteLine($"Cliente: {cita.ClienteId}");
        Console.WriteLine($"Empleado: {cita.EmpleadoId}");
        Console.WriteLine($"Servicio: {cita.ServicioId}");
        Console.WriteLine($"Fecha: {cita.FechaHora:dd/MM/yyyy HH:mm}");
        Console.WriteLine($"Estado: {cita.Estado}");
        Console.WriteLine($"Precio: {cita.Precio}");
    }
}

