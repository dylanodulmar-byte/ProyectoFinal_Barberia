
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class EmpleadoBLL
{
    private readonly IEmpleadoRepositorio _repositorio;

    public EmpleadoBLL(IEmpleadoRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public List<Empleado> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public Empleado? ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _repositorio.ObtenerPorId(id);
    }

    public void Agregar(Empleado empleado)
    {
        if (string.IsNullOrWhiteSpace(empleado.Nombre))
            throw new ArgumentException("El nombre del empleado es obligatorio.");

        if (string.IsNullOrWhiteSpace(empleado.Cargo))
            throw new ArgumentException("El cargo es obligatorio.");

        if (empleado.PorcentajeComision < 0 || empleado.PorcentajeComision > 100)
            throw new ArgumentException("La comisión debe estar entre 0 y 100.");

        _repositorio.Agregar(empleado);
    }

    public void Actualizar(Empleado empleado)
    {
        if (empleado.Id <= 0)
            throw new ArgumentException("El ID no es válido.");

        if (string.IsNullOrWhiteSpace(empleado.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(empleado.Cargo))
            throw new ArgumentException("El cargo es obligatorio.");

        if (empleado.PorcentajeComision < 0 || empleado.PorcentajeComision > 100)
            throw new ArgumentException("La comisión debe estar entre 0 y 100.");

        _repositorio.Actualizar(empleado);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID no es válido.");

        _repositorio.Eliminar(id);
    }
}

