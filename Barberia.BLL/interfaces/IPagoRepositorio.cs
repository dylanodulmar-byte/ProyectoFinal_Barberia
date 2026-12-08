
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Interfaces;

public interface IPagoRepositorio
{
    List<Pago> ObtenerTodos();
    Pago? ObtenerPorId(int id);
    void Agregar(Pago pago);
    void Actualizar(Pago pago);
    void Eliminar(int id);
}

