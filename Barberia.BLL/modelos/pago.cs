namespace Barberia.BLL.Modelos;

public class Pago
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; } = DateTime.Now;
    public string MetodoPago { get; set; } = "";
    public string Estado { get; set; } = "Pendiente";
}
