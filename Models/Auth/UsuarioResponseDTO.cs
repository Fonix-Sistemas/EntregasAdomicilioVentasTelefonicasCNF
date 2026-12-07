using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Auth
{
    public class UsuarioResponseDTO
    {
        public int id_usuario { get; set; }
        public string usuario { get; set; }
        public int id_perfil { get; set; }
        public string nombre { get; set; }
        public string Token { get; set; }
    }
}
