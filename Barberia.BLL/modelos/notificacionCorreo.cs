namespace Barberia.BLL.Modelos;

public class NotificacionCorreo : Notificacion
{
    public override string Enviar(string destinatario, string mensaje)
    {
        return $"Correo enviado a {destinatario}: {mensaje}";
    }
}