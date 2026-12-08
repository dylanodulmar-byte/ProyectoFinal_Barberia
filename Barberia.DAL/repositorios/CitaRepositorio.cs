
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class CitaRepositorio : ICitaRepositorio
{
    private readonly BarberiaContexto _contexto;

    public CitaRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Cita> ObtenerTodas()
    {
        return _contexto.Citas
            .OrderBy(c => c.FechaHora)
            .ToList();
    }

    public Cita? ObtenerPorId(int id)
    {
        return _contexto.Citas
            .FirstOrDefault(c => c.Id == id);
    }

    public void Agregar(Cita cita)
    {
        _contexto.Citas.Add(cita);
        _contexto.SaveChanges();
    }

    public void Actualizar(Cita cita)
    {
        _contexto.Citas.Update(cita);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var cita = ObtenerPorId(id);

        if (cita != null)
        {
            _contexto.Citas.Remove(cita);
            _contexto.SaveChanges();
        }
    }
}
