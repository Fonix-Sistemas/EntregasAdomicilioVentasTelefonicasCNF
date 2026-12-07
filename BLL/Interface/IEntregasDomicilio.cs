using Models.Auth;
using Models.EntregasDomicilio;
using Models.FormasPago;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interface
{
    public interface IEntregasDomicilio
    {
        Task<IEnumerable<ChoferResponseDTO>> GetListChofer();
        Task<IEnumerable<PedidoResponseDTO>> GetListPedidos();
        Task<IEnumerable<PedidoReporteListResponseDTO>> GetPedido(string pedido,string pfil);
        Task<ApiResponseDto> ProgramaPedido(RegisterPedidoResponseDTO model);
        Task<IEnumerable<PedidoReporteListResponseDTO>> ReportePedidosConcluidos();
        Task<IEnumerable<PedidoReporteListResponseDTO>> GetListPedidoFormaPagoDefinida(FiltroPedidosFormaPago data);
        Task<IEnumerable<PedidoReporteListResponseDTO>> GetListPedidoReporte(FiltroReporte data);
        Task<IEnumerable<PedidoReporteListResponseDTO>> GetListPedidoVT();
        
        Task<IEnumerable<SolicitudesNCDTO>> GetListBonosNC(string cliente);
        Task<IEnumerable<SolicitudesNotaCreditoDTO>> GetListNotaCreditoNC(string cliente);
        Task<IEnumerable<SolicitudesNotaCreditoDTO>> GetListDepositos(string cliente);
        Task<IEnumerable<PedidoResponseDTO>> GetListPedidosVT();
        Task<ApiResponseDto> AsignaFormaPagoPedido(RegistraFormaPagoPedido model);

        Task<ApiResponseDto> EditaFormaPagoPedido(FormasPagosDto request);
        Task<IEnumerable<FormasPagoPedido>> GetFPPedido(int id_programacion);
        Task<IEnumerable<FormasPagoPedidoDTO>> GetListFormasPagoPedidoPrograma(string IdProgramacion);
    }
}
