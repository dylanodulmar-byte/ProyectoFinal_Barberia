using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Barberia.DAL.Contexto;

public class BarberiaContextoFactory
    : IDesignTimeDbContextFactory<BarberiaContexto>
{
    public BarberiaContexto CreateDbContext(string[] args)
    {
        var opciones = new DbContextOptionsBuilder<BarberiaContexto>()
            .UseSqlite("Data Source=Barberia_Migrada.db")
            .Options;

        return new BarberiaContexto(opciones);
    }
}
