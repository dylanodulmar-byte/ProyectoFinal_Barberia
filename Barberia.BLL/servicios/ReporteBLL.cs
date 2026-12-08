using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class ReporteBLL
{
    private readonly IClienteRepositorio _clienteRepositorio;
    private readonly IEmpleadoRepositorio _empleadoRepositorio;
    private readonly ICitaRepositorio _citaRepositorio;
    private readonly IPagoRepositorio _pagoRepositorio;

    public ReporteBLL(
        IClienteRepositorio clienteRepositorio,
        IEmpleadoRepositorio empleadoRepositorio,
        ICitaRepositorio citaRepositorio,
        IPagoRepositorio pagoRepositorio)
    {
        _clienteRepositorio = clienteRepositorio;
        _empleadoRepositorio = empleadoRepositorio;
        _citaRepositorio = citaRepositorio;
        _pagoRepositorio = pagoRepositorio;
    }

    public ResumenBarberia GenerarResumen()
    {
        var citas = _citaRepositorio.ObtenerTodas();

        var pagosPagados = _pagoRepositorio.ObtenerTodos()
            .Where(p => p.Estado == "Pagado");

        return new ResumenBarberia
        {
            ClientesActivos = _clienteRepositorio.ObtenerTodos().Count,
            EmpleadosActivos = _empleadoRepositorio.ObtenerTodos().Count,

            TotalCitas = citas.Count,
            CitasPendientes = citas.Count(c => c.Estado == "Pendiente"),
            CitasCompletadas = citas.Count(c => c.Estado == "Completada"),
            CitasCanceladas = citas.Count(c => c.Estado == "Cancelada"),

            IngresosRecibidos = pagosPagados.Sum(p => p.Monto),
            TotalPagos = pagosPagados.Count()
        };
    }
}