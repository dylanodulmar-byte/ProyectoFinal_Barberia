namespace Barberia.BLL.Modelos;

public class Empleado
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Cargo { get; set; } = "Barbero";
    public decimal PorcentajeComision { get; set; }
    public bool Activo { get; set; } = true;
}
