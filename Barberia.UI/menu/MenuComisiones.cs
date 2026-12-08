
using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuComisiones
{
    private readonly ComisionBLL _comisionBLL;

    public MenuComisiones(ComisionBLL comisionBLL)
    {
        _comisionBLL = comisionBLL;
    }

    public void Mostrar()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== GESTIÓN DE COMISIONES =====");
            Console.WriteLine("1. Calcular comisión de una cita");
            Console.WriteLine("2. Listar comisiones");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            try
            {
                switch (opcion)
                {
                    case 1:
                        Calcular();
                        break;
                    case 2:
                        Listar();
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

    private void Calcular()
    {
        Console.Write("ID de la cita completada: ");
        int citaId = int.Parse(Console.ReadLine()!);

        _comisionBLL.CalcularYRegistrar(citaId);

        Console.WriteLine("Comisión calculada y registrada correctamente.");
    }

    private void Listar()
    {
        var comisiones = _comisionBLL.ObtenerTodas();

        if (comisiones.Count == 0)
        {
            Console.WriteLine("No hay comisiones registradas.");
            return;
        }

        foreach (var comision in comisiones)
        {
            Console.WriteLine(
                $"ID: {comision.Id} | Empleado: {comision.EmpleadoId} | " +
                $"Cita: {comision.CitaId} | Porcentaje: {comision.Porcentaje}% | " +
                $"Monto: {comision.Monto:C} | Fecha: {comision.Fecha:dd/MM/yyyy}");
        }
    }
}

