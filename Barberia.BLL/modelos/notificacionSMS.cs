namespace Barberia.BLL.Modelos;

public class NotificacionSMS : Notificacion
{
    public override string Enviar(string destinatario, string mensaje)
    {
        return $"SMS enviado a {destinatario}: {mensaje}";
    }
}