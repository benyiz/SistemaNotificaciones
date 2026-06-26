// Program.cs
var service = new PedidoService(new NotificadorConsola());
service.ProcesarPedido("Pedido de Lampara procesado");

var service1 = new PedidoService(new NotificadorEmail());
service1.ProcesarPedido("Pedido de Foco procesado");

var service2 = new PedidoService(new NotificadorSMS());
service2.ProcesarPedido("Pedido de Mancuerna procesado");