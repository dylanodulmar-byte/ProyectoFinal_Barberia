namespace Barberia.BLL.Modelos;

public class ConsumoProducto
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
}
