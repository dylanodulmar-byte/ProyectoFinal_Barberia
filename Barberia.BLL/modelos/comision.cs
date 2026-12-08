namespace Barberia.BLL.Modelos;

public class Comision
{
    public int Id { get; set; }
    public int EmpleadoId { get; set; }
    public int CitaId { get; set; }
    public decimal Porcentaje { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
}
