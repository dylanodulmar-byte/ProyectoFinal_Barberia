using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface ICategoriaRepositorio
{
    List<Categoria> ObtenerTodos();
    Categoria? ObtenerPorId(int id);
    void Agregar(Categoria categoria);
    void Actualizar(Categoria categoria);
    void Eliminar(int id);
}
