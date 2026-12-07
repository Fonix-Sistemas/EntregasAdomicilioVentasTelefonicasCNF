using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.EntregasDomicilio
{
    public class SolicitudesResponseDTO
    {
        public int Id { get; set; }
        public int? Solicitud { get; set; }

        public int? Folio { get; set; }

        public string Usuario_Solicita { get; set; }
        public string Usuario_Actualiza { get; set; }
        public string Usuario_Registra { get; set; }
        public int? Dias { get; set; }
        public string Clt { get; set; }
        public string Cliente { get; set; }
        [Display(Name = "Trámite")]
        public string Tramite { get; set; }
        public string Factura { get; set; }
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }
        public string descPlan { get; set; }
        [Display(Name = "Fecha entrega")]
        public DateTime createdate { get; set; }
        public string FechaCom { get; set; }
        [Display(Name = "Fecha de Activación")]
        public DateTime? fActivacion { get; set; }
        public string NC_Comision { get; set; }
        public string NC_SIM { get; set; }
        public string FactPe { get; set; }
        public string Tipo { get; set; }
        public string clavePlan { get; set; }
        public string Tipo_Comision { get; set; }

        public string Plan
        {
            get
            {
                return $"{this.clavePlan}-{this.descPlan}";
            }
            set { }
        }
        public decimal? Recuperacion_sim { get; set; }
        public decimal? Monto { get; set; }
        public decimal MontoSim
        {
            get
            {

                if (this.Cliente.Contains("4070") && this.clavePlan.StartsWith("Y"))
                {
                    return 58;
                }
                else if (String.IsNullOrEmpty(this.Telefono) || this.clavePlan.StartsWith("Y"))
                {
                    return 0;
                }
                else if (!string.IsNullOrEmpty(this.Tipo_Comision))
                {
                    if (this.Tipo_Comision.Contains("Complementaria"))
                    {
                        return 0;
                    }
                }
                else
                {
                    return 58;
                }
                return 0;

            }
        }
    }
}
