using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class CategoriaBLL
{
    private readonly ICategoriaRepositorio _categoriaRepositorio;

    public CategoriaBLL(ICategoriaRepositorio categoriaRepositorio)
    {
        _categoriaRepositorio = categoriaRepositorio;
    }

    public List<Categoria> ObtenerTodos()
    {
        return _categoriaRepositorio.ObtenerTodos();
    }

    public Categoria? ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _categoriaRepositorio.ObtenerPorId(id);
    }

    public void Agregar(Categoria categoria)
    {
        Validar(categoria);
        categoria.Activo = true;
        _categoriaRepositorio.Agregar(categoria);
    }

    public void Actualizar(Categoria categoria)
    {
        if (categoria.Id <= 0)
            throw new ArgumentException("El ID no es válido.");

        var existente = _categoriaRepositorio.ObtenerPorId(categoria.Id);

        if (existente == null)
            throw new ArgumentException("La categoría no existe.");

        Validar(categoria);
        categoria.Activo = true;
        _categoriaRepositorio.Actualizar(categoria);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID no es válido.");

        var categoria = _categoriaRepositorio.ObtenerPorId(id);

        if (categoria == null)
            throw new ArgumentException("La categoría no existe.");

        _categoriaRepositorio.Eliminar(id);
    }

    private void Validar(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            throw new ArgumentException("Debe indicar el nombre de la categoría.");
    }
}
