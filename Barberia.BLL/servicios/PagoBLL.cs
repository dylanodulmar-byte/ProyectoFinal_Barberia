
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class PagoBLL
{
    private readonly IPagoRepositorio _pagoRepositorio;
    private readonly ICitaRepositorio _citaRepositorio;

    public PagoBLL(
        IPagoRepositorio pagoRepositorio,
        ICitaRepositorio citaRepositorio)
    {
        _pagoRepositorio = pagoRepositorio;
        _citaRepositorio = citaRepositorio;
    }

    public List<Pago> ObtenerTodos()
    {
        return _pagoRepositorio.ObtenerTodos();
    }

    public Pago? ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _pagoRepositorio.ObtenerPorId(id);
    }

    public void Agregar(Pago pago)
    {
        if (pago.Monto <= 0)
            throw new ArgumentException("El monto debe ser mayor que cero.");

        if (string.IsNullOrWhiteSpace(pago.MetodoPago))
            throw new ArgumentException("Debe indicar el método de pago.");

        var cita = _citaRepositorio.ObtenerPorId(pago.CitaId);

        if (cita == null)
            throw new ArgumentException("La cita no existe.");

        if (cita.Estado == "Cancelada")
            throw new ArgumentException("No se puede pagar una cita cancelada.");

        decimal totalPagado = _pagoRepositorio.ObtenerTodos()
            .Where(p => p.CitaId == pago.CitaId && p.Estado != "Anulado")
            .Sum(p => p.Monto);

        if (totalPagado + pago.Monto > cita.Precio)
            throw new ArgumentException("El pago supera el precio de la cita.");

        pago.FechaPago = DateTime.Now;
        pago.Estado = "Pagado";

        _pagoRepositorio.Agregar(pago);
    }

    public void Actualizar(Pago pago)
    {
        if (pago.Id <= 0)
            throw new ArgumentException("El ID del pago no es válido.");

        if (pago.Monto <= 0)
            throw new ArgumentException("El monto debe ser mayor que cero.");

        if (string.IsNullOrWhiteSpace(pago.MetodoPago))
            throw new ArgumentException("Debe indicar el método de pago.");

        var existente = _pagoRepositorio.ObtenerPorId(pago.Id);

        if (existente == null)
            throw new ArgumentException("El pago no existe.");

        var cita = _citaRepositorio.ObtenerPorId(pago.CitaId);

        if (cita == null)
            throw new ArgumentException("La cita no existe.");

        if (cita.Estado == "Cancelada")
            throw new ArgumentException("No se puede pagar una cita cancelada.");

        decimal otrosPagos = _pagoRepositorio.ObtenerTodos()
            .Where(p => p.CitaId == pago.CitaId &&
                        p.Id != pago.Id &&
                        p.Estado != "Anulado")
            .Sum(p => p.Monto);

        if (otrosPagos + pago.Monto > cita.Precio)
            throw new ArgumentException("El pago supera el precio de la cita.");

        pago.FechaPago = DateTime.Now;
        pago.Estado = "Pagado";

        _pagoRepositorio.Actualizar(pago);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID no es válido.");

        _pagoRepositorio.Eliminar(id);
    }
}

