namespace Barberia.BLL.Modelos;

public abstract class Notificacion
{
    public abstract string Enviar(string destinatario, string mensaje);
}