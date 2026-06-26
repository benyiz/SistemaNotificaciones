public class PedidoService
{
    private INotificador _notificador;

    public PedidoService(INotificador notificador)
    {
        _notificador = notificador;
    }

    public void ProcesarPedido(string mensaje)
    {
        _notificador.Enviar(mensaje);
    }
}