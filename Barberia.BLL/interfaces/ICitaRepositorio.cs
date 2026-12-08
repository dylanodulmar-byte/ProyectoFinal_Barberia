
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface ICitaRepositorio
{
    List<Cita> ObtenerTodas();
    Cita? ObtenerPorId(int id);
    void Agregar(Cita cita);
    void Actualizar(Cita cita);
    void Eliminar(int id);
}

