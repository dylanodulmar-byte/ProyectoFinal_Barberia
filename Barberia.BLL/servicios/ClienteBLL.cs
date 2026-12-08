
using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;

namespace Barberia.BLL.Servicios;

public class ClienteBLL
{
    private readonly IClienteRepositorio _repositorio;

    public ClienteBLL(IClienteRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public List<Cliente> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public Cliente? ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _repositorio.ObtenerPorId(id);
    }

    public void Agregar(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nombre))
            throw new ArgumentException("El nombre del cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(cliente.Telefono))
            throw new ArgumentException("El teléfono es obligatorio.");

        _repositorio.Agregar(cliente);
    }

    public void Actualizar(Cliente cliente)
    {
        if (cliente.Id <= 0)
            throw new ArgumentException("El ID no es válido.");

        if (string.IsNullOrWhiteSpace(cliente.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(cliente.Telefono))
            throw new ArgumentException("El teléfono es obligatorio.");

        _repositorio.Actualizar(cliente);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID no es válido.");

        _repositorio.Eliminar(id);
    }
}

