
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class ComisionBLL
{
    private readonly IComisionRepositorio _comisionRepositorio;
    private readonly IEmpleadoRepositorio _empleadoRepositorio;
    private readonly ICitaRepositorio _citaRepositorio;

    public ComisionBLL(
        IComisionRepositorio comisionRepositorio,
        IEmpleadoRepositorio empleadoRepositorio,
        ICitaRepositorio citaRepositorio)
    {
        _comisionRepositorio = comisionRepositorio;
        _empleadoRepositorio = empleadoRepositorio;
        _citaRepositorio = citaRepositorio;
    }

    public List<Comision> ObtenerTodas()
    {
        return _comisionRepositorio.ObtenerTodos();
    }

    public void CalcularYRegistrar(int citaId)
    {
        if (citaId <= 0)
            throw new ArgumentException("El ID de la cita no es válido.");

        var cita = _citaRepositorio.ObtenerPorId(citaId);

        if (cita == null)
            throw new ArgumentException("La cita no existe.");

        if (cita.Estado != "Completada")
            throw new ArgumentException("Solo se pueden calcular comisiones de citas completadas.");

        if (_comisionRepositorio.ObtenerTodos().Any(c => c.CitaId == citaId))
            throw new ArgumentException("Esta cita ya tiene una comisión registrada.");

        var empleado = _empleadoRepositorio.ObtenerPorId(cita.EmpleadoId);

        if (empleado == null)
            throw new ArgumentException("El empleado no existe o está inactivo.");

        if (empleado.PorcentajeComision < 0 || empleado.PorcentajeComision > 100)
            throw new ArgumentException("El porcentaje de comisión no es válido.");

        decimal monto = cita.Precio * empleado.PorcentajeComision / 100;

        var comision = new Comision
        {
            EmpleadoId = empleado.Id,
            CitaId = cita.Id,
            Porcentaje = empleado.PorcentajeComision,
            Monto = monto,
            Fecha = DateTime.Now
        };

        _comisionRepositorio.Agregar(comision);
    }
}
