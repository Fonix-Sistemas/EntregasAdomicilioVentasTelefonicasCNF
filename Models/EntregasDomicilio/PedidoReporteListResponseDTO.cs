using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.EntregasDomicilio
{
    
    public class PedidoReporteListResponseDTO
    {

        public string pedido { get; set; } = null!;
        public string fecha_pedido { get; set; } = null!;
        public string fecha_prometida { get; set; } = null!;
        public string daf { get; set; } = null!;
        public string nombre { get; set; } = null!;
        public string total_unidades { get; set; } = null!;
        public decimal total_a_facturar { get; set; }
        public string condicion_pago { get; set; } = null!;
        public string uso_cfdi { get; set; } = null!;
        public string forma_pago { get; set; } = null!;
        public string fecha_entrega { get; set; } = null!;
        public string chofer { get; set; } = null!;
        public string estatus { get; set; } = null!;
        public string descripcionfp { get; set; } = null!;
        public string usuario { get; set; } = null!;
        public int Id_programacion { get; set; }
        public string estado { get; set; } = null!;
        public List<FormasPagoPedido> FormasPagoL { get; set; } = null!;
        public decimal? totalFormasPago { get; set; }
        public string? RUBRO { get; set; }
    }
    public class FormasPagoPedido
    {
        public string id_folio_forma_pago { get; set; } = null!;
        public decimal monto { get; set; }
        public string tipo { get; set; } = null!;
        public string descPlan { get; set; } = null!;
        public int id_forma_pago { get; set; } = 0;
        public string nc_comision { get; set; } = null!;
        public string es_bono { get; set; } = null!;
    }
    public class FacturaBono
    {
        public decimal total { get; set; }
        public int id_programacion_vt { get; set; } = 0;

    }

}
