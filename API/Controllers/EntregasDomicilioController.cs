using BLL.Interface;
using BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Auth;
using Models.EntregasDomicilio;

namespace API.Controllers
{
    //[AllowAnonymous]
    [Authorize]
    public class EntregasDomicilioController : BaseApiController
    {
        private readonly IEntregasDomicilio _entregasDomicilio;
        public EntregasDomicilioController(IEntregasDomicilio entregasDomicilio)
        {
            _entregasDomicilio = entregasDomicilio;
        }
        [HttpGet("LisChofer")]
        public async Task<ActionResult> ListadoChofer()
        {
            var datos = await _entregasDomicilio.GetListChofer();
            return Ok(datos);
        }
        [HttpGet("LisPedidos")]
        public async Task<ActionResult> ListadoPedidos()
        {
            var datos = await _entregasDomicilio.GetListPedidos();
            return Ok(datos);
        }
        [HttpGet("PedidoVT")]
        public async Task<ActionResult> GetPedidoVT2(string pedido,string pfil)
        {
            var datos = await _entregasDomicilio.GetPedido(pedido, pfil);
            return Ok(datos);
        }
        [HttpPost("[action]")]
        public async Task<ActionResult> ProgramarPedido([FromBody] RegisterPedidoResponseDTO model)
        {
            var datos = await _entregasDomicilio.ProgramaPedido(model);
            return Ok(datos);
        }
        [HttpGet("PedidosConFormaPago")]
        public async Task<ActionResult> PedidosConFormaPago([FromQuery] FiltroPedidosFormaPago data)
        {
            var datos = await _entregasDomicilio.GetListPedidoFormaPagoDefinida(data);
            return Ok(datos);
        }
        [HttpGet("PedidosReporte")]
        public async Task<ActionResult> ReportePedidos([FromQuery] FiltroReporte data)
        {
            var datos = await _entregasDomicilio.GetListPedidoReporte(data);
            return Ok(datos);
        }
        [HttpGet("PedidosEntregadosVT")]
        public async Task<ActionResult> PedidosEntregadosVT()
        {
            var datos = await _entregasDomicilio.GetListPedidoVT();
            return Ok(datos);
        }
        [HttpGet("GetListPedidosEntregadosVT")]
        public async Task<ActionResult> GetListPedidosEntregadosVT()
        {
            var datos = await _entregasDomicilio.ReportePedidosConcluidos();
            return Ok(datos);
        }
        [HttpGet("BonosNC")]
        public async Task<ActionResult> BonosNC([FromQuery] string  cliente)
        {
            var datos = await _entregasDomicilio.GetListBonosNC(cliente);
            return Ok(datos);
        }
        [HttpGet("NotaCreditoNC")]
        public async Task<ActionResult> NotaCreditoNC([FromQuery] string cliente)
        {
            var datos = await _entregasDomicilio.GetListNotaCreditoNC(cliente);
            return Ok(datos);
        }
        [HttpGet("DepositosDAF")]
        public async Task<ActionResult> DepositosDAF([FromQuery] string cliente)
        {
            var datos = await _entregasDomicilio.GetListDepositos(cliente);
            return Ok(datos);
        }
        [HttpGet("LisPedidosVT")]
        public async Task<ActionResult> ListadoPedidosVT()
        {
            
            var datos = await _entregasDomicilio.GetListPedidosVT();
            return Ok(datos);
        }

        [HttpPost("[action]")]
        public async Task<ActionResult> AsignaFormasPagoPedido([FromBody] RegistraFormaPagoPedido model)
        {
            var datos = await _entregasDomicilio.AsignaFormaPagoPedido(model);
            return Ok(datos);
        }

        [HttpPost("[action]")]
        public async Task<ActionResult> ActualizaFormaPagoPedido([FromBody] FormasPagosDto request)
        {
            var datos = await _entregasDomicilio.EditaFormaPagoPedido(request);
            return Ok(datos);
        }
        //[HttpGet("PedidoVT")]
        //public async Task<ActionResult> GetFPedidoVT(int id_programacion)
        //{
        //    var datos = await _entregasDomicilio.GetFPPedido(id_programacion);
        //    return Ok(datos);
        //}

        [HttpGet("FormasPagoPedido")]
        public async Task<ActionResult> FormasPagoPedido([FromQuery] string IdProgramacion)
        {
            var datos = await _entregasDomicilio.GetListFormasPagoPedidoPrograma(IdProgramacion);
            return Ok(datos);
        }
    }
}
