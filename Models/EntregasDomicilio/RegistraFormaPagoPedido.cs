using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.EntregasDomicilio
{
    public class RegistraFormaPagoPedido
    {
        public string pedido { get; set; } = null!;
        public decimal total_a_facturar { get; set; }=0;
        public string forma_pago { get; set; } = null!;
        public List<formas_pago> ListMetodoPago { get; set; } = null!;
        public string usuario { get; set; } = null!;
        public string estatus { get; set; } = null!;
        public string? rubro { get; set; }
    }
    /*public class formas_pago
    {
        public string idx { get; set; } = null!;
        public string clave { get; set; } = null!;
        public decimal monto { get; set; } = 0;
        public string tipo { get; set; } = null!;
    }*/
    public class formas_pago
    {
        public string id_folio_forma_pago { get; set; } = null!;
        public string descPlan { get; set; } = null!;
        public decimal monto { get; set; } = 0;
        public string tipo { get; set; } = null!;
        public int id_forma_pago { get; set; } = 0;
    }

    public class FormaPagos
    {
        public int? id_forma_pago { get; set; }
        public int? id_programacion { get; set; }
        public string? id_folio_forma_pago { get; set; }
        public string? clave { get; set; }
        public decimal? monto { get; set; }
        public string? tipo { get; set; }
        public string? usuario_solicita { get; set; }
    }

    public class FormasPagosDto
    {
        public List<FormaPagos>? FormasPagoLista { get; set; }
    }
    public class RubroPedido
    {
        public string?   rubro { get; set; }
        public string? pedido { get; set; }
        public string? estatus { get; set; }
    }
    public class ClienteBonoParcial
    {
        public string? cliente { get; set; }
        public decimal monto_original { get; set; } = 0;
    }
}
