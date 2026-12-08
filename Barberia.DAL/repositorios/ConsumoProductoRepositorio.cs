using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class ConsumoProductoRepositorio : IConsumoProductoRepositorio
{
    private readonly BarberiaContexto _contexto;

    public ConsumoProductoRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<ConsumoProducto> ObtenerTodos()
    {
        return _contexto.ConsumosProductos.OrderBy(c => c.Fecha).ToList();
    }

    public ConsumoProducto? ObtenerPorId(int id)
    {
        return _contexto.ConsumosProductos.FirstOrDefault(c => c.Id == id);
    }

    public void Agregar(ConsumoProducto consumo)
    {
        _contexto.ConsumosProductos.Add(consumo);
        _contexto.SaveChanges();
    }

    public void Actualizar(ConsumoProducto consumo)
    {
        _contexto.ConsumosProductos.Update(consumo);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var consumo = ObtenerPorId(id);

        if (consumo != null)
        {
            _contexto.ConsumosProductos.Remove(consumo);
            _contexto.SaveChanges();
        }
    }
}
