using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Auth
{
    public class LoginRequestDTO
    {
        [Required(ErrorMessage = "Username requerido")]
        public string username { get; set; }
        [Required(ErrorMessage = "Password requerido")]
        public string password { get; set; }
    }
}
