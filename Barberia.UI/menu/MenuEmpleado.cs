
using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuEmpleados
{
    private readonly EmpleadoBLL _empleadoBLL;

    public MenuEmpleados(EmpleadoBLL empleadoBLL)
    {
        _empleadoBLL = empleadoBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE EMPLEADOS =====");
            Console.WriteLine("1. Registrar empleado");
            Console.WriteLine("2. Listar empleados");
            Console.WriteLine("3. Buscar empleado por ID");
            Console.WriteLine("4. Modificar empleado");
            Console.WriteLine("5. Desactivar empleado");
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
            var empleado = new Empleado();

            Console.Write("Nombre: ");
            empleado.Nombre = Console.ReadLine() ?? "";

            Console.Write("Teléfono: ");
            empleado.Telefono = Console.ReadLine() ?? "";

            Console.Write("Cargo: ");
            empleado.Cargo = Console.ReadLine() ?? "";

            Console.Write("Porcentaje de comisión: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal comision))
            {
                Console.WriteLine("Porcentaje no válido.");
                return;
            }

            empleado.PorcentajeComision = comision;

            _empleadoBLL.Agregar(empleado);

            Console.WriteLine("Empleado registrado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Listar()
    {
        var empleados = _empleadoBLL.ObtenerTodos();

        Console.WriteLine("\n--- LISTA DE EMPLEADOS ---");

        foreach (var empleado in empleados)
        {
            Console.WriteLine($"ID: {empleado.Id} | Nombre: {empleado.Nombre} | Teléfono: {empleado.Telefono} | Cargo: {empleado.Cargo} | Comisión: {empleado.PorcentajeComision}%");
        }

        if (empleados.Count == 0)
            Console.WriteLine("No hay empleados registrados.");
    }

    private void Buscar()
    {
        Console.Write("Introduzca el ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var empleado = _empleadoBLL.ObtenerPorId(id);

        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado.");
            return;
        }

        Console.WriteLine($"Nombre: {empleado.Nombre}");
        Console.WriteLine($"Teléfono: {empleado.Telefono}");
        Console.WriteLine($"Cargo: {empleado.Cargo}");
        Console.WriteLine($"Comisión: {empleado.PorcentajeComision}%");
    }

    private void Modificar()
    {
        Console.Write("ID del empleado: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var empleado = _empleadoBLL.ObtenerPorId(id);

        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        empleado.Nombre = Console.ReadLine() ?? "";

        Console.Write("Nuevo teléfono: ");
        empleado.Telefono = Console.ReadLine() ?? "";

        Console.Write("Nuevo cargo: ");
        empleado.Cargo = Console.ReadLine() ?? "";

        Console.Write("Nuevo porcentaje de comisión: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal comision))
        {
            Console.WriteLine("Porcentaje no válido.");
            return;
        }

        empleado.PorcentajeComision = comision;

        try
        {
            _empleadoBLL.Actualizar(empleado);
            Console.WriteLine("Empleado modificado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Desactivar()
    {
        Console.Write("ID del empleado que desea desactivar: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        try
        {
            _empleadoBLL.Eliminar(id);
            Console.WriteLine("Operación realizada.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

