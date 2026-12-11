using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface IProductoRepositorio
{
    List<Producto> ObtenerTodos();
    Producto? ObtenerPorId(int id);
    Producto? ObtenerPorIdIncluyendoInactivos(int id);
    void Agregar(Producto producto);
    void Actualizar(Producto producto);
    void Eliminar(int id);
}
