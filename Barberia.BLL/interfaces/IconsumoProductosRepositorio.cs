using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface IConsumoProductoRepositorio
{
    List<ConsumoProducto> ObtenerTodos();
    ConsumoProducto? ObtenerPorId(int id);
    void Agregar(ConsumoProducto consumo);
    void Actualizar(ConsumoProducto consumo);
    void Eliminar(int id);
}
