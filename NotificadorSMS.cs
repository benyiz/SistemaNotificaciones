public class NotificadorSMS : INotificador
{
    public void Enviar(string mensaje)
    {
         Console.WriteLine($"[SMS] {mensaje}");
    }
}