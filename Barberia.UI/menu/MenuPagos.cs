
using Barberia.BLL.Modelos;
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuPagos
{
    private readonly PagoBLL _pagoBLL;

    public MenuPagos(PagoBLL pagoBLL)
    {
        _pagoBLL = pagoBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE PAGOS =====");
            Console.WriteLine("1. Registrar pago");
            Console.WriteLine("2. Listar pagos");
            Console.WriteLine("3. Buscar pago");
            Console.WriteLine("4. Modificar pago");
            Console.WriteLine("5. Eliminar pago");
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
                    Eliminar();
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
            var pago = new Pago();

            Console.Write("ID de la cita: ");
            if (!int.TryParse(Console.ReadLine(), out int citaId))
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            pago.CitaId = citaId;

            Console.Write("Monto del pago: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                Console.WriteLine("Monto no válido.");
                return;
            }

            pago.Monto = monto;

            Console.Write("Método de pago (Efectivo, Tarjeta o Transferencia): ");
            pago.MetodoPago = Console.ReadLine() ?? "";

            _pagoBLL.Agregar(pago);

            Console.WriteLine("Pago registrado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Listar()
    {
        var pagos = _pagoBLL.ObtenerTodos();

        Console.WriteLine("\n--- LISTA DE PAGOS ---");

        foreach (var pago in pagos)
        {
            MostrarDatos(pago);
        }

        if (pagos.Count == 0)
            Console.WriteLine("No hay pagos registrados.");
    }

    private void Buscar()
    {
        Console.Write("ID del pago: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        try
        {
            var pago = _pagoBLL.ObtenerPorId(id);

            if (pago == null)
            {
                Console.WriteLine("Pago no encontrado.");
                return;
            }

            MostrarDatos(pago);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Modificar()
    {
        Console.Write("ID del pago que desea modificar: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        try
        {
            var pago = _pagoBLL.ObtenerPorId(id);

            if (pago == null)
            {
                Console.WriteLine("Pago no encontrado.");
                return;
            }

            Console.Write("Nuevo ID de la cita: ");
            if (!int.TryParse(Console.ReadLine(), out int citaId))
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            pago.CitaId = citaId;

            Console.Write("Nuevo monto: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                Console.WriteLine("Monto no válido.");
                return;
            }

            pago.Monto = monto;

            Console.Write("Nuevo método de pago: ");
            pago.MetodoPago = Console.ReadLine() ?? "";

            _pagoBLL.Actualizar(pago);

            Console.WriteLine("Pago modificado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Eliminar()
    {
        Console.Write("ID del pago que desea eliminar: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        try
        {
            _pagoBLL.Eliminar(id);
            Console.WriteLine("Pago eliminado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void MostrarDatos(Pago pago)
    {
        Console.WriteLine(
            $"ID: {pago.Id} | Cita: {pago.CitaId} | Monto: {pago.Monto} | Método: {pago.MetodoPago} | Fecha: {pago.FechaPago} | Estado: {pago.Estado}");
    }
}

