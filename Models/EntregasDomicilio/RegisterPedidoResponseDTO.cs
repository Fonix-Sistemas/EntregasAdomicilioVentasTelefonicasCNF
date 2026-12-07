using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.EntregasDomicilio
{
    public class RegisterPedidoResponseDTO
    {
        public string pedido { get; set; } = null!;
        public string fecha_entrega { get; set; } = null!;
        public string chofer { get; set; } = null!;
        public string estatus { get; set; } = null!;
        //public decimal efectivo { get; set; } = 0;
        //public bool nota_credito { get; set; } = false!;
        //public bool deposito { get; set; } = false!;
        //public bool bono { get; set; } = false!;
        public string total_a_facturar { get; set; } = null!;
        public string rubro { get; set; } = null!;
    }
}
