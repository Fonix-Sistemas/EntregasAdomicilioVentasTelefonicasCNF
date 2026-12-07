using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.FormasPago
{
    public class SolicitudesNCDTO
    {
        public int Id { get; set; }
        public string descPlan { get; set; } = null!;        
        public decimal? Monto { get; set; }
       
    }

    public class SolicitudesNotaCreditoDTO
    {
        public string documento { get; set; }
        public string aplicacion { get; set; } = null!;
        public decimal? monto { get; set; }

    }

    public class FormasPagoPedidoDTO
    {
        public string tipo { get; set; } = null!;
        public decimal? monto { get; set; }

    }
}
