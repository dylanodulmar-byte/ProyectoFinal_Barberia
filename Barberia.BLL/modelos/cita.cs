namespace Barberia.BLL.Modelos;

public class Cita
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int EmpleadoId { get; set; }
    public int ServicioId { get; set; }
    public DateTime FechaHora { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public decimal Precio { get; set; }
}
