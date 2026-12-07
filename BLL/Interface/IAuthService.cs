using Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interface
{
    public interface IAuthService
    {
        Task<UsuarioResponseDTO> Login(LoginRequestDTO model);
    }
}
