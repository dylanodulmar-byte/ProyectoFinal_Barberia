namespace Barberia.BLL.Modelos;

public class ResumenBarberia
{
    public int ClientesActivos { get; set; }
    public int EmpleadosActivos { get; set; }

    public int TotalCitas { get; set; }
    public int CitasPendientes { get; set; }
    public int CitasCompletadas { get; set; }
    public int CitasCanceladas { get; set; }

    public decimal IngresosRecibidos { get; set; }
    public int TotalPagos { get; set; }
}