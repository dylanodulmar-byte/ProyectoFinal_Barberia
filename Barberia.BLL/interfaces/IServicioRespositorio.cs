using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface IServicioRepositorio
{
    List<Servicio> ObtenerTodos();
    Servicio? ObtenerPorId(int id);
    void Agregar(Servicio servicio);
    void Actualizar(Servicio servicio);
    void Eliminar(int id);
}
