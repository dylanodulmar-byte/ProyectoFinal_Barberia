
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface IComisionRepositorio
{
    List<Comision> ObtenerTodos();

    Comision? ObtenerPorId(int id);

    void Agregar(Comision comision);

    void Eliminar(int id);
}

