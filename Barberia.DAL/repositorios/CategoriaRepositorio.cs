using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly BarberiaContexto _contexto;

    public CategoriaRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Categoria> ObtenerTodos()
    {
        return _contexto.Categorias
            .Where(c => c.Activo)
            .OrderBy(c => c.Nombre)
            .ToList();
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _contexto.Categorias
            .FirstOrDefault(c => c.Id == id && c.Activo);
    }

    public void Agregar(Categoria categoria)
    {
        _contexto.Categorias.Add(categoria);
        _contexto.SaveChanges();
    }

    public void Actualizar(Categoria categoria)
    {
        _contexto.Categorias.Update(categoria);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var categoria = _contexto.Categorias.Find(id);

        if (categoria != null)
        {
            categoria.Activo = false;
            _contexto.SaveChanges();
        }
    }
}
