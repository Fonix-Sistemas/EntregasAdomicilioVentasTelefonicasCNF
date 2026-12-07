using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Persistencia;
using Microsoft.Extensions.Configuration;
using BLL.Interface;
using Dapper;
using Models.EntregasDomicilio;

namespace BLL.Service.Helpers
{
    public class Alerta  
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        //Email Settings: 
        string EmailSend = "alertas.operaciones@fonix.com.mx";
        string ApplicationPassword = "gbvwrnzztndvgrwl";

        public Alerta(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("Planescon");
        }
        public string EnviarCorreo(int id)
        {
            System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            string cuerpo = string.Empty;
            string titulo = string.Empty;
            string datos = "<ul>";
            var linkregistrar = $"<br/><a href='http://activaciones.fonix.com.mx/ControlDoc/pospago/Comision/registrarnc?folio={id}'>Registrar</a>";
            using (IDbConnection cn = new SqlConnection(_configuration.GetConnectionString("Planescon")))
            {
                cn.Open();
                var solicitudes = cn.Query<SolicitudesResponseDTO>($"select * from Solicitud_NC_Fact WITH (NOLOCK) " +
                    $"WHERE Folio={id}").ToList();
                titulo = "<b>SE HAN REGISTRADO SOLICITUDES PARA NOTA DE CREDITO</b> <br/><hr/>";

                if (solicitudes.FirstOrDefault().Tipo != "NC")
                {
                    titulo = "<b>SE HAN REGISTRADO SOLICITUDES PARA FACTURA PAGO EN EFECTIVO</b> <br/><hr/>";
                    linkregistrar = $"<br/><a href='http://activaciones.fonix.com.mx/ControlDoc/pospago/Comision/registrarfpe?folio={id}'>Registrar</a>";
                }

                titulo += $"<br><b>Cliente:</b> {solicitudes.FirstOrDefault().Cliente}";

                foreach (var row in solicitudes)
                {
                    var noDefinido = "No Definido";
                    noDefinido.Trim().Split(' ');

                    var descriPlan = (row.descPlan == null) ? noDefinido.Trim().Split(' ') : row.descPlan.Trim().Split(' ');


                    if (string.IsNullOrEmpty(row.Telefono))
                    {
                        if (descriPlan[0] == "Portaciones")
                        {
                            var palabra1 = row.descPlan.Trim().Replace("Portaciones", "");
                            datos += $"<li><b>Portaciones </b>{palabra1} - <b>Monto: </b> {row.Monto}</li>";
                        }
                        else
                        {
                            datos += $"<li><b>Permanencia:</b>{row.descPlan} - <b>Monto: </b> {row.Monto}</li>";
                        }
                    }
                    else
                    {
                        if (descriPlan[0] == "Portaciones")
                        {
                            var palabra1 = row.descPlan.Trim().Replace("Portaciones", "");
                            datos += $"<li><b>Portaciones </b>{palabra1} - <b>Monto: </b> {row.Monto}</li>";
                        }
                        else
                        {
                            datos += $"<li><b>Teléfono: </b> {row.Telefono} - <b>Monto: </b> {row.Monto} - <b>Solicitud: </b> {row.Solicitud} </li>";
                        }
                    }
                }

                datos += "</ul>";

                msg.Subject = "Solicitud de Nota de credito ";
                if (solicitudes.FirstOrDefault().Tipo != "NC")
                {
                    msg.Subject = "Solicitud de Factura pago en efectivo ";
                }
            }

            //var linkregistrar = $"<br/><a href='http://localhost:65244/Comisiones/Pendientes/{id}'>Registrar</a>";
            //var linkregistrar = $"<br/><a href='http://activaciones.fonix.com.mx/ComisionesDAF/Comisiones/Pendientes/{id}'>Registrar</a>";


            cuerpo = $"{titulo}{datos}{linkregistrar}";


            //Dirección de correo electrónico a la que queremos enviar el mensaje
            // msg.Bcc.Add("diana.mendoza@fonix.com.mx"); //
            msg.To.Add("ana.nava@fonix.com.mx,amauri.vazquez@fonix.com.mx,bethzay.becerra@fonix.com.mx");
            //msg.To.Add("remedios.mendiola@fonix.com.mx,jorge.hinojosa@fonix.com.mx");

            msg.SubjectEncoding = System.Text.Encoding.UTF8;
            msg.Body = cuerpo;

            //Si no queremos que se envíe como HTML
            msg.IsBodyHtml = true;
            //Correo electronico desd el cual enviamos el mensaje
            msg.From = new System.Net.Mail.MailAddress(EmailSend);
            //msg.From = new System.Net.Mail.MailAddress("alertas.operacionesfonix@gmail.com");
            //msg.From = new System.Net.Mail.MailAddress("fernando.hernandez@fonix.com.mx");
            /*-------------------------CLIENTE DE CORREO----------------------*/

            //Creamos un objeto de cliente de correo
            System.Net.Mail.SmtpClient cliente = new System.Net.Mail.SmtpClient();
            cliente.UseDefaultCredentials = false;

            //credenciales del correo emisor
            //cliente.Credentials = new System.Net.NetworkCredential("alertas.operaciones@fonix.com.mx", "Fonix.2021"); 
            cliente.Credentials = new System.Net.NetworkCredential(EmailSend, ApplicationPassword);
            //cliente.Credentials = new System.Net.NetworkCredential("fernando.hernandez@fonix.com.mx", " ");

            //cliente.Host = "smtp.gmail.com";
            cliente.Host = "smtp.office365.com";
            cliente.Port = 587;
            cliente.EnableSsl = true;
            //sE AÑADE LBRERIA
            //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            /*-------------------------ENVIO DE CORREO----------------------*/
            try
            {
                //cliente.SendMailAsync(msg);
                //Enviamos el mensaje      
                cliente.Send(msg);
                return "OK";
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                //Aquí gestionamos los errores al intentar enviar el correo
                //throw new Exception(ex.Message);
                return ex.Message;
            }
        }

        #region Alerta Bonos
        //private string EnviarCorreoBonos()
        //{
        //    /*-------------------------ENVIO DE CORREO USANDO UN JOB EN SQL----------------------*/
        //    try
        //    {
        //        //Enviamos el mensaje      
                
        //        using var DbConn = new SqlConnection(connectionString);
        //        SqlCommand ExecJob = new SqlCommand();
        //        ExecJob.CommandType = CommandType.StoredProcedure;
        //        ExecJob.CommandText = "msdb.dbo.sp_start_job";
        //        ExecJob.Parameters.AddWithValue("@job_name", "VM_ENVIOBONOS");
        //        ExecJob.Connection = DbConn; //assign the connection to the command.
        //        using (DbConn)
        //        {
        //            DbConn.Open();
        //            using (ExecJob)
        //            {
        //                ExecJob.ExecuteNonQuery(); //EJECUTAMOS EL JOB EN SQL SERVER
        //            }
        //        }
        //        return "OK";
        //    }
        //    catch (Exception ex)
        //    {
        //        //Aquí gestionamos los errores al intentar enviar el correo 
        //        return ex.Message;  
                
        //    }
        //}
        #endregion
    }
}
