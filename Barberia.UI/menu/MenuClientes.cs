
using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuClientes
{
    private readonly ClienteBLL _clienteBLL;

    public MenuClientes(ClienteBLL clienteBLL)
    {
        _clienteBLL = clienteBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE CLIENTES =====");
            Console.WriteLine("1. Registrar cliente");
            Console.WriteLine("2. Listar clientes");
            Console.WriteLine("3. Buscar cliente por ID");
            Console.WriteLine("4. Modificar cliente");
            Console.WriteLine("5. Desactivar cliente");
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
            var cliente = new Cliente();

            Console.Write("Nombre: ");
            cliente.Nombre = Console.ReadLine() ?? "";

            Console.Write("Teléfono: ");
            cliente.Telefono = Console.ReadLine() ?? "";

            Console.Write("Correo: ");
            cliente.Correo = Console.ReadLine() ?? "";

            _clienteBLL.Agregar(cliente);

            Console.WriteLine("Cliente registrado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Listar()
    {
        var clientes = _clienteBLL.ObtenerTodos();

        Console.WriteLine("\n--- LISTA DE CLIENTES ---");

        foreach (var cliente in clientes)
        {
            Console.WriteLine($"ID: {cliente.Id} | Nombre: {cliente.Nombre} | Teléfono: {cliente.Telefono} | Correo: {cliente.Correo}");
        }

        if (clientes.Count == 0)
            Console.WriteLine("No hay clientes registrados.");
    }

    private void Buscar()
    {
        Console.Write("Introduzca el ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var cliente = _clienteBLL.ObtenerPorId(id);

        if (cliente == null)
        {
            Console.WriteLine("Cliente no encontrado.");
            return;
        }

        Console.WriteLine($"Nombre: {cliente.Nombre}");
        Console.WriteLine($"Teléfono: {cliente.Telefono}");
        Console.WriteLine($"Correo: {cliente.Correo}");
    }

    private void Modificar()
    {
        Console.Write("ID del cliente: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var cliente = _clienteBLL.ObtenerPorId(id);

        if (cliente == null)
        {
            Console.WriteLine("Cliente no encontrado.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        cliente.Nombre = Console.ReadLine() ?? "";

        Console.Write("Nuevo teléfono: ");
        cliente.Telefono = Console.ReadLine() ?? "";

        Console.Write("Nuevo correo: ");
        cliente.Correo = Console.ReadLine() ?? "";

        try
        {
            _clienteBLL.Actualizar(cliente);
            Console.WriteLine("Cliente modificado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Desactivar()
    {
        Console.Write("ID del cliente que desea desactivar: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        try
        {
            _clienteBLL.Eliminar(id);
            Console.WriteLine("Operación realizada.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

