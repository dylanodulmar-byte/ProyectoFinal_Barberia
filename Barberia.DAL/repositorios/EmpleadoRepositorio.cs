
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class EmpleadoRepositorio : IEmpleadoRepositorio
{
    private readonly BarberiaContexto _contexto;

    public EmpleadoRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Empleado> ObtenerTodos()
    {
        return _contexto.Empleados
            .Where(e => e.Activo)
            .ToList();
    }

    public Empleado? ObtenerPorId(int id)
    {
        return _contexto.Empleados
            .FirstOrDefault(e => e.Id == id && e.Activo);
    }

    public void Agregar(Empleado empleado)
    {
        _contexto.Empleados.Add(empleado);
        _contexto.SaveChanges();
    }

    public void Actualizar(Empleado empleado)
    {
        _contexto.Empleados.Update(empleado);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var empleado = ObtenerPorId(id);

        if (empleado != null)
        {
            empleado.Activo = false;
            _contexto.SaveChanges();
        }
    }
}

