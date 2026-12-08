
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface IEmpleadoRepositorio
{
    List<Empleado> ObtenerTodos();
    Empleado? ObtenerPorId(int id);
    void Agregar(Empleado empleado);
    void Actualizar(Empleado empleado);
    void Eliminar(int id);
}
