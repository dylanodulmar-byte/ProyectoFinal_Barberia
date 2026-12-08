using Barberia.BLL.Interfaces;
using Barberia.DAL.Contexto;
using Barberia.BLL.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Barberia.DAL.Repositorios;

public class ServicioRepositorio : IServicioRepositorio
{
    private readonly BarberiaContexto _contexto;

    public ServicioRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Servicio> ObtenerTodos()
    {
        return _contexto.Servicios
            .Where(s => s.Activo)
            .ToList();
    }

    public Servicio? ObtenerPorId(int id)
    {
        return _contexto.Servicios
            .FirstOrDefault(s => s.Id == id && s.Activo);
    }

    public void Agregar(Servicio servicio)
    {
        _contexto.Servicios.Add(servicio);
        _contexto.SaveChanges();
    }

    public void Actualizar(Servicio servicio)
    {
        _contexto.Servicios.Update(servicio);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var servicio = ObtenerPorId(id);

        if (servicio != null)
        {
            servicio.Activo = false;
            _contexto.SaveChanges();
        }
    }
}