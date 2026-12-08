
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface IClienteRepositorio
{
    List<Cliente> ObtenerTodos();
    Cliente? ObtenerPorId(int id);
    void Agregar(Cliente cliente);
    void Actualizar(Cliente cliente);
    void Eliminar(int id);
}

