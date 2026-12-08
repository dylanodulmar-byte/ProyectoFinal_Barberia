
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class PagoRepositorio : IPagoRepositorio
{
    private readonly BarberiaContexto _contexto;

    public PagoRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Pago> ObtenerTodos()
    {
        return _contexto.Pagos
            .OrderBy(p => p.FechaPago)
            .ToList();
    }

    public Pago? ObtenerPorId(int id)
    {
        return _contexto.Pagos
            .FirstOrDefault(p => p.Id == id);
    }

    public void Agregar(Pago pago)
    {
        _contexto.Pagos.Add(pago);
        _contexto.SaveChanges();
    }

    public void Actualizar(Pago pago)
    {
        _contexto.Pagos.Update(pago);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var pago = ObtenerPorId(id);

        if (pago != null)
        {
            _contexto.Pagos.Remove(pago);
            _contexto.SaveChanges();
        }
    }
}

