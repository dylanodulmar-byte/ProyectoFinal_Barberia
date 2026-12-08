using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class ServicioBLL
{
    private readonly IServicioRepositorio _repositorio;

    public ServicioBLL(IServicioRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public List<Servicio> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public Servicio? ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _repositorio.ObtenerPorId(id);
    }

    public void Agregar(Servicio servicio)
    {
        if (string.IsNullOrWhiteSpace(servicio.Nombre))
            throw new ArgumentException("El nombre del servicio es obligatorio.");

        if (servicio.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor que cero.");

        if (servicio.DuracionMinutos <= 0)
            throw new ArgumentException("La duración debe ser mayor que cero.");

        _repositorio.Agregar(servicio);
    }

    public void Actualizar(Servicio servicio)
    {
        if (servicio.Id <= 0)
            throw new ArgumentException("El ID no es válido.");

        if (string.IsNullOrWhiteSpace(servicio.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (servicio.Precio <= 0 || servicio.DuracionMinutos <= 0)
            throw new ArgumentException("El precio y la duración deben ser mayores que cero.");

        _repositorio.Actualizar(servicio);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID no es válido.");

        _repositorio.Eliminar(id);
    }
}
