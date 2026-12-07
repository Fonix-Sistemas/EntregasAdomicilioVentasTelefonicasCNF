using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.EntregasDomicilio
{
    public class BonoFolioResponseDTO
    {
        public string id_folio_forma_pago { get; set; }
        public string usuario_solicita { get; set; }
        public string tipo { get; set; }
        public int id_programacion { get; set; }
    }
}
