using EspacioAccesoDatos;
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
        private Cadeteria cadeteria = new DataBreeder().generarCadeteria();
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadete ADCadetes;
        private AccesoADatosPedido ADPedidos;
        public CadeteriaController()
        {

            DataBreeder dbreed = new();
            string genPath(string pathArchivo) { return Directory.GetCurrentDirectory() + pathArchivo; };
            string FPFCadeteria = genPath("\\Cadeteria.json");
            string FPFCadetes = genPath("\\Cadetes.json");
            string FPFPedidos = genPath("\\Pedidos.json");

            if (!File.Exists(FPFCadeteria)) dbreed.crearJsonCadeteria(FPFCadeteria);
            ADCadeteria = new AccesoADatosCadeteria();
            cadeteria = ADCadeteria.Obtener();
            if (!File.Exists(FPFCadetes)) dbreed.crearJsonCadetes(FPFCadetes);
            ADCadetes = new AccesoADatosCadete();
            cadeteria.ListadoCadetes = ADCadetes.Obtener();
            if (!File.Exists(FPFPedidos)) dbreed.crearJsonPedidos(FPFPedidos, cadeteria.ListadoCadetes);
            ADPedidos = new AccesoADatosPedido();
            cadeteria.ListadoPedidos = ADPedidos.Obtener();




        }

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

        [HttpPost("agregarPedido")]
        public IActionResult AgregarPedido(Pedido pedido)
        {
            cadeteria.AltaPedidos(pedido);
            return NoContent();
        }
        [HttpGet("agregarPedidoAuto")]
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