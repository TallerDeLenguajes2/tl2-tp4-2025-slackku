using EspacioCadete;
using EspacioCadeteria;
using EspacioPedido;
using Microsoft.AspNetCore.Mvc;

namespace CadeteriaController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CadeteriaController : ControllerBase
    {
        private static Cadeteria cadeteria = new DataBreeder().generarCadeteria();
        [HttpGet("pedidos")]
        public ActionResult<List<Pedido>> GetPedidos()
        {
            return cadeteria.ListadoPedidos;
        }

        [HttpGet("cadetes")]
        public ActionResult<List<Cadete>> GetCadetes()
        {
            return cadeteria.ListadoCadetes;
        }

        [HttpGet("informe")]
        public ActionResult<Informe> GetInforme()
        {
            return cadeteria.Informe();
        }

        [HttpPost("agregar")]
        public IActionResult AgregarPedido(Pedido pedido)
        {
            cadeteria.AltaPedidos(pedido);
            return NoContent();
        }
        [HttpGet("agregarAuto")]
        public IActionResult AgregarPedidoAuto()
        {
            cadeteria.CargarPedidoAuto();
            return NoContent();
        }

        [HttpPut("asignar/{idPedido}/{idCadete}")]
        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            cadeteria.AsignarCadeteAPedidos(idPedido, idCadete);
            return NoContent();
        }
        [HttpPut("cambiarEstado/{idPedido}/{nuevoEstado}")]
        public IActionResult CambiarEstadoPedido(int idPedido, int nuevoEstado)
        {
            cadeteria.CambiarEstadoPedido(idPedido, nuevoEstado);
            return NoContent();
        }
        [HttpPut("cambiarCadete/{idPedido}/{idNuevoCadete}")]
        public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
        {
            cadeteria.ReasignarPedido(idPedido, idNuevoCadete);
            return NoContent();
        }
    }
}