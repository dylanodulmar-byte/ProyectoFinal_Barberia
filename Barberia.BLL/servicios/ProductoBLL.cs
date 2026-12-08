
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class ProductoBLL
{
    private readonly IProductoRepositorio _productoRepositorio;
    private readonly ICategoriaRepositorio _categoriaRepositorio;

    public ProductoBLL(
        IProductoRepositorio productoRepositorio,
        ICategoriaRepositorio categoriaRepositorio)
    {
        _productoRepositorio = productoRepositorio;
        _categoriaRepositorio = categoriaRepositorio;
    }

    public List<Producto> ObtenerTodos()
    {
        return _productoRepositorio.ObtenerTodos();
    }

    public Producto? ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _productoRepositorio.ObtenerPorId(id);
    }

    public void Agregar(Producto producto)
    {
        Validar(producto);

        producto.Activo = true;
        _productoRepositorio.Agregar(producto);
    }

    public void Actualizar(Producto producto)
    {
        if (producto.Id <= 0)
            throw new ArgumentException("El ID no es válido.");

        var existente = _productoRepositorio.ObtenerPorId(producto.Id);

        if (existente == null)
            throw new ArgumentException("El producto no existe.");

        Validar(producto);

        producto.Activo = true;
        _productoRepositorio.Actualizar(producto);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID no es válido.");

        var producto = _productoRepositorio.ObtenerPorId(id);

        if (producto == null)
            throw new ArgumentException("El producto no existe.");

        _productoRepositorio.Eliminar(id);
    }

    private void Validar(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ArgumentException("Debe indicar el nombre del producto.");

        if (producto.CategoriaId <= 0)
            throw new ArgumentException("Debe seleccionar una categoría válida.");

        var categoria = _categoriaRepositorio.ObtenerPorId(producto.CategoriaId);

        if (categoria == null)
            throw new ArgumentException("La categoría no existe o está inactiva.");

        if (producto.Cantidad < 0)
            throw new ArgumentException("La cantidad no puede ser negativa.");

        if (producto.PrecioCompra <= 0 || producto.PrecioVenta <= 0)
            throw new ArgumentException("Los precios deben ser mayores que cero.");

        if (producto.StockMinimo < 0)
            throw new ArgumentException("El stock mínimo no puede ser negativo.");

        if (producto.PrecioVenta < producto.PrecioCompra)
            throw new ArgumentException("El precio de venta no puede ser menor que el precio de compra.");
    }
}

