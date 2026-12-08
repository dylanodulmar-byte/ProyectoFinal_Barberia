
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class CitaBLL
{
    private readonly ICitaRepositorio _citaRepositorio;
    private readonly IClienteRepositorio _clienteRepositorio;
    private readonly IEmpleadoRepositorio _empleadoRepositorio;
    private readonly IServicioRepositorio _servicioRepositorio;

    public CitaBLL(
        ICitaRepositorio citaRepositorio,
        IClienteRepositorio clienteRepositorio,
        IEmpleadoRepositorio empleadoRepositorio,
        IServicioRepositorio servicioRepositorio)
    {
        _citaRepositorio = citaRepositorio;
        _clienteRepositorio = clienteRepositorio;
        _empleadoRepositorio = empleadoRepositorio;
        _servicioRepositorio = servicioRepositorio;
    }

    public List<Cita> ObtenerTodas()
    {
        return _citaRepositorio.ObtenerTodas();
    }

    public Cita? ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _citaRepositorio.ObtenerPorId(id);
    }

    public void Agregar(Cita cita)
    {
        if (cita.FechaHora <= DateTime.Now)
            throw new ArgumentException("La fecha de la cita debe ser futura.");

        var cliente = _clienteRepositorio.ObtenerPorId(cita.ClienteId);
        if (cliente == null)
            throw new ArgumentException("El cliente no existe o está inactivo.");

        var empleado = _empleadoRepositorio.ObtenerPorId(cita.EmpleadoId);
        if (empleado == null)
            throw new ArgumentException("El empleado no existe o está inactivo.");

        var servicio = _servicioRepositorio.ObtenerPorId(cita.ServicioId);
        if (servicio == null)
            throw new ArgumentException("El servicio no existe o está inactivo.");

        DateTime nuevaFinalizacion = cita.FechaHora.AddMinutes(servicio.DuracionMinutos);

        foreach (var existente in _citaRepositorio.ObtenerTodas())
        {
            if (existente.EmpleadoId != cita.EmpleadoId ||
                existente.Estado == "Cancelada")
                continue;

            var servicioExistente = _servicioRepositorio.ObtenerPorId(existente.ServicioId);

            if (servicioExistente == null)
                continue;

            DateTime finalizacionExistente = existente.FechaHora
                .AddMinutes(servicioExistente.DuracionMinutos);

            if (cita.FechaHora < finalizacionExistente &&
                existente.FechaHora < nuevaFinalizacion)
            {
                throw new ArgumentException(
                    "El empleado ya tiene otra cita en ese horario.");
            }
        }

        cita.Precio = servicio.Precio;
        cita.Estado = "Pendiente";

        _citaRepositorio.Agregar(cita);
    }

    public void Actualizar(Cita cita)
    {
        if (cita.Id <= 0)
            throw new ArgumentException("El ID no es válido.");

        var existente = _citaRepositorio.ObtenerPorId(cita.Id);

        if (existente == null)
            throw new ArgumentException("La cita no existe.");

        if (cita.Estado == "Cancelada" || cita.Estado == "Completada")
        {
            if (existente.Estado == "Cancelada")
                throw new ArgumentException("La cita ya está cancelada.");

            if (existente.Estado == "Completada")
                throw new ArgumentException("La cita ya está completada.");

            if (cita.Estado == "Completada" && cita.FechaHora > DateTime.Now)
                throw new ArgumentException("No se puede completar una cita futura.");

            _citaRepositorio.Actualizar(cita);
            return;
        }

        if (cita.FechaHora <= DateTime.Now)
            throw new ArgumentException("La fecha de la cita debe ser futura.");

        var servicio = _servicioRepositorio.ObtenerPorId(cita.ServicioId);

        if (servicio == null)
            throw new ArgumentException("El servicio no existe o está inactivo.");

        var cliente = _clienteRepositorio.ObtenerPorId(cita.ClienteId);
        var empleado = _empleadoRepositorio.ObtenerPorId(cita.EmpleadoId);

        if (cliente == null || empleado == null)
            throw new ArgumentException("El cliente o empleado no existe o está inactivo.");

        DateTime nuevaFinalizacion = cita.FechaHora.AddMinutes(servicio.DuracionMinutos);

        foreach (var otra in _citaRepositorio.ObtenerTodas())
        {
            if (otra.Id == cita.Id ||
                otra.EmpleadoId != cita.EmpleadoId ||
                otra.Estado == "Cancelada")
                continue;

            var otroServicio = _servicioRepositorio.ObtenerPorId(otra.ServicioId);

            if (otroServicio == null)
                continue;

            DateTime finalizacionOtra = otra.FechaHora
                .AddMinutes(otroServicio.DuracionMinutos);

            if (cita.FechaHora < finalizacionOtra &&
                otra.FechaHora < nuevaFinalizacion)
            {
                throw new ArgumentException(
                    "El empleado ya tiene otra cita en ese horario.");
            }
        }

        cita.Precio = servicio.Precio;
        _citaRepositorio.Actualizar(cita);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID no es válido.");

        _citaRepositorio.Eliminar(id);
    }
}
