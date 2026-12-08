
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class ComisionRepositorio : IComisionRepositorio
{
    private readonly BarberiaContexto _contexto;

    public ComisionRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Comision> ObtenerTodos()
    {
        return _contexto.Comisiones
            .OrderBy(c => c.Fecha)
            .ToList();
    }

    public Comision? ObtenerPorId(int id)
    {
        return _contexto.Comisiones
            .FirstOrDefault(c => c.Id == id);
    }

    public void Agregar(Comision comision)
    {
        _contexto.Comisiones.Add(comision);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var comision = ObtenerPorId(id);

        if (comision != null)
        {
            _contexto.Comisiones.Remove(comision);
            _contexto.SaveChanges();
        }
    }
}

