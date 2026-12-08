using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class ConsumoProductoBLL
{
    private readonly IConsumoProductoRepositorio _consumoRepositorio;
    private readonly IProductoRepositorio _productoRepositorio;
    private readonly ICitaRepositorio _citaRepositorio;

    public ConsumoProductoBLL(
        IConsumoProductoRepositorio consumoRepositorio,
        IProductoRepositorio productoRepositorio,
        ICitaRepositorio citaRepositorio)
    {
        _consumoRepositorio = consumoRepositorio;
        _productoRepositorio = productoRepositorio;
        _citaRepositorio = citaRepositorio;
    }

    public List<ConsumoProducto> ObtenerTodos()
    {
        return _consumoRepositorio.ObtenerTodos();
    }

    public void Agregar(ConsumoProducto consumo)
    {
        if (consumo.Cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        var cita = _citaRepositorio.ObtenerPorId(consumo.CitaId);

        if (cita == null || cita.Estado == "Cancelada")
            throw new ArgumentException("La cita no existe o está cancelada.");

        var producto = _productoRepositorio.ObtenerPorId(consumo.ProductoId);

        if (producto == null)
            throw new ArgumentException("El producto no existe o está inactivo.");

        if (producto.Cantidad < consumo.Cantidad)
            throw new ArgumentException("No hay suficiente existencia del producto.");

        producto.Cantidad -= consumo.Cantidad;

        _productoRepositorio.Actualizar(producto);

        consumo.Fecha = DateTime.Now;
        _consumoRepositorio.Agregar(consumo);
    }

    public void Eliminar(int id)
    {
        var consumo = _consumoRepositorio.ObtenerPorId(id);

        if (consumo == null)
            throw new ArgumentException("El consumo no existe.");

        var producto = _productoRepositorio.ObtenerPorId(consumo.ProductoId);

        if (producto != null)
        {
            producto.Cantidad += consumo.Cantidad;
            _productoRepositorio.Actualizar(producto);
        }

        _consumoRepositorio.Eliminar(id);
    }
}
