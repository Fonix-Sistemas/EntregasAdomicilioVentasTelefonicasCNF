using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.EntregasDomicilio
{
    public class PedidoReporteResponseDTO
    {
    }
    public class FiltroReporte
    {
        public string? chofer { get; set; } = "";
        public string? fecha { get; set; } = "";
    }
    public class FiltroPedidosFormaPago
    {
        public string? fechaInicio { get; set; } = "";
        public string? fechaFin { get; set; } = "";
        public string? pedido { get; set; } = "";
    }
}
