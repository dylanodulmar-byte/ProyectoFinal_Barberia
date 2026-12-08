using Barberia.BLL.Interfaces;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;

namespace Barberia.DAL.Repositorios;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly BarberiaContexto _contexto;

    public ClienteRepositorio(BarberiaContexto contexto)
    {
        _contexto = contexto;
    }

    public List<Cliente> ObtenerTodos()
    {
        return _contexto.Clientes
            .Where(c => c.Activo)
            .ToList();
    }

    public Cliente? ObtenerPorId(int id)
    {
        return _contexto.Clientes
            .FirstOrDefault(c => c.Id == id && c.Activo);
    }

    public void Agregar(Cliente cliente)
    {
        _contexto.Clientes.Add(cliente);
        _contexto.SaveChanges();
    }

    public void Actualizar(Cliente cliente)
    {
        _contexto.Clientes.Update(cliente);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var cliente = ObtenerPorId(id);

        if (cliente != null)
        {
            cliente.Activo = false;
            _contexto.SaveChanges();
        }
    }
}

