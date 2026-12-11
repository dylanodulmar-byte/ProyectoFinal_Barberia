using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class ProductoRepositorio : IProductoRepositorio
{
    private readonly BarberiaContexto _contexto;

    public ProductoRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Producto> ObtenerTodos()
    {
        return _contexto.Productos
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _contexto.Productos
            .FirstOrDefault(p => p.Id == id && p.Activo);
    }

    public Producto? ObtenerPorIdIncluyendoInactivos(int id)
    {
        return _contexto.Productos.Find(id);
    }

    public void Agregar(Producto producto)
    {
        _contexto.Productos.Add(producto);
        _contexto.SaveChanges();
    }

    public void Actualizar(Producto producto)
    {
        _contexto.Productos.Update(producto);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var producto = _contexto.Productos.Find(id);

        if (producto != null)
        {
            producto.Activo = false;
            _contexto.SaveChanges();
        }
    }
}
