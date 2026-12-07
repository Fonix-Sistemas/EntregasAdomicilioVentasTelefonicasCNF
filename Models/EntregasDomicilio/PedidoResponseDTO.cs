using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.EntregasDomicilio
{
    public class PedidoResponseDTO
    {
        public string pedido { get; set; } = null!;
        public string fecha_pedido { get; set; } = null!;
        public string fecha_prometida { get; set; } = null!;
        public string daf { get; set; } = null!;
        public string nombre { get; set; } = null!;
        public string total_unidades { get; set; } = null!;
        public string total_a_facturar { get; set; } = null!;
        public string condicion_pago { get; set; } = null!;
        public string uso_cfdi { get; set; } = null!;
        public string forma_pago { get; set; } = null!;
        public string fecha_entrega { get; set; } = null!;
        public string chofer { get; set; } = null!;
        public string estatus { get; set; } = null!;
        public string descripcionfp { get; set; } = null!;
        public string rubro { get; set; } = null!;
        public int Id_programacion { get; set; } = 0;
        //public Boolean nota_credito { get; set; } = false!;
        //public Boolean bono { get; set; } = false!;
        //public Boolean deposito { get; set; } = false!;
        public string usuario { get; set; }
    }
}
