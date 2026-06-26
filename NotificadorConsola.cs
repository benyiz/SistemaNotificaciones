public class NotificadorConsola : INotificador
{
    public void Enviar(string mensaje)
    {
         Console.WriteLine($"[Consola] {mensaje}");
    }
}