using Barberia.BLL.Servicios;

namespace Barberia.UI.Menu;

public class MenuReporte
{
    private readonly ReporteBLL _reporteBLL;

    public MenuReporte(ReporteBLL reporteBLL)
    {
        _reporteBLL = reporteBLL;
    }

    public void Mostrar()
    {
        var resumen = _reporteBLL.GenerarResumen();

        Console.WriteLine("\n================================");
        Console.WriteLine("       REPORTE GENERAL");
        Console.WriteLine("================================");

        Console.WriteLine("\n--- PERSONAL Y CLIENTES ---");
        Console.WriteLine($"Clientes activos: {resumen.ClientesActivos}");
        Console.WriteLine($"Empleados activos: {resumen.EmpleadosActivos}");

        Console.WriteLine("\n--- CITAS ---");
        Console.WriteLine($"Total de citas: {resumen.TotalCitas}");
        Console.WriteLine($"Pendientes: {resumen.CitasPendientes}");
        Console.WriteLine($"Completadas: {resumen.CitasCompletadas}");
        Console.WriteLine($"Canceladas: {resumen.CitasCanceladas}");

        Console.WriteLine("\n--- INGRESOS ---");
        Console.WriteLine($"Pagos recibidos: {resumen.TotalPagos}");
        Console.WriteLine($"Total ingresado: {resumen.IngresosRecibidos:C}");

        Console.WriteLine("\n================================");
        Console.WriteLine("       FIN DEL REPORTE");
        Console.WriteLine("================================");
    }
}