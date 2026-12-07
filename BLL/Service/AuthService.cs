using BLL.Exceptions;
using BLL.Interface;
using Dapper;
using Data.Persistencia;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Models.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class AuthService : IAuthService
    {
        private readonly Conexion _conexion;
        private JwtSettings _jwtSettings;

        public AuthService(Conexion conexion, IOptions<JwtSettings> jwtSettings)
        {
            _conexion = conexion;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<UsuarioResponseDTO> Login(LoginRequestDTO model)
        {
            UsuarioDTO usuario = new UsuarioDTO();
            using (var cn = _conexion.CreateConnection())
            {
                //cn.Open();
                //var p = new DynamicParameters();
                //p.Add("user", model.username);
                //p.Add("pass", model.password);
                usuario = await cn.QueryFirstOrDefaultAsync<UsuarioDTO>("select u.Id_usuario,u.Usuario,u.Nombre,r.Descripcion,u.Id_rol from [TI].[Usuarios] u  left join ti.Roles r on u.Id_rol=r.Id_Rol  where Usuario=@user and Password=@pass and Activo=1", new {user= model.username,pass= model.password });

               //usuario = await cn.QueryFirstOrDefaultAsync<UsuarioDTO>("SP_LoginCajaChica", p, null, commandType: CommandType.StoredProcedure);

                if (usuario is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "El usuario no existe"
                    });
                }

                //var roles = ListRoles();
                //var rl = new DynamicParameters();
                //rl.Add("idUser", usuario.id_usuario);
                //var roles = await cn.QueryAsync<RolesDTO>("SP_RolesUserCajaChica", rl, null, commandType: CommandType.StoredProcedure);

                return new UsuarioResponseDTO
                {
                    id_usuario = usuario.id_usuario,
                    usuario = usuario.usuario,
                    nombre = usuario.nombre,
                    Token = CreateToken(usuario),
                    id_perfil=usuario.id_rol
                }; 
            }
        }


        private string CreateToken(UsuarioDTO user)
        {
            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.NameId,user.id_usuario.ToString()),
                new Claim("userId", user.id_usuario.ToString()),
                new Claim("nombre", user.nombre),
                new Claim("usuario", user.usuario),
            };

            
                var claim = new Claim(ClaimTypes.Role, user.descripcion);
                claims.Add(claim);
            

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
            var tokenDescription = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.Add(_jwtSettings.ExpireTime),
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescription);
            return tokenHandler.WriteToken(token);
        }
    }
}
