public class NotificadorEmail : INotificador
{
    public void Enviar(string mensaje)
    {
         Console.WriteLine($"[Email] {mensaje}");
    }
}