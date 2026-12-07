using BLL.Exceptions;
using BLL.Interface;
using BLL.Service.Helpers;
using Dapper;
using Data.Persistencia;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Models.EntregasDomicilio;
using Models.FormasPago;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace BLL.Service
{
    public class EntregasDomicilioService : IEntregasDomicilio
    {
        private readonly Conexion _conexion;
        private readonly Alerta _alerta;
        public EntregasDomicilioService(Conexion conexion, Alerta alerta)
        {
            _conexion = conexion;
            _alerta = alerta;
        }

        public async Task<IEnumerable<ChoferResponseDTO>> GetListChofer()
        {
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                var listado = await cn.QueryAsync<ChoferResponseDTO>("SP_EntregADomicilio_GetChofer", p, null, commandType: CommandType.StoredProcedure);


                if (listado is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron colaboradores con el puesto de chofer o almacenista"
                    });
                }
                return listado.ToList();
            }


        }

        public async Task<IEnumerable<PedidoResponseDTO>> GetListPedidos()
        {
            
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                var listado = await cn.QueryAsync<PedidoResponseDTO>("SP_EntregADomicilio_GetPedidos", p, null, commandType: CommandType.StoredProcedure);


                if (listado is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }

                

                return listado.ToList();
            }
        }
        //public async Task<IEnumerable<PedidoReporteListResponseDTO>> GetListPedidos()
        //{
        //    List<PedidoReporteListResponseDTO> listadoFinal = new List<PedidoReporteListResponseDTO>();
        //    using (var cn = _conexion.CreateConnection())
        //    {
        //        cn.Open();

        //        var p = new DynamicParameters();
        //        var listado = await cn.QueryAsync<PedidoResponseDTO>("SP_EntregADomicilio_GetPedidos", p, null, commandType: CommandType.StoredProcedure);


        //        if (listado is null)
        //        {
        //            throw new CustomException(HttpStatusCode.BadRequest, new
        //            {
        //                mensaje = "No se encontraron pedidos"
        //            });
        //        }

        //        foreach (var item in listado)
        //        {
        //            var formasPagoLista = await cn.QueryAsync<FormasPagoPedido>("SP_FormasPagoPedidoVT", new { id = item.Id_programacion }, commandType: CommandType.StoredProcedure);


        //            var totalFormasPago = formasPagoLista.Sum(x => x.monto);

        //            listadoFinal.Add(new PedidoReporteListResponseDTO
        //            {
        //                pedido = item.pedido,
        //                fecha_pedido = item.fecha_pedido,
        //                fecha_prometida = item.fecha_prometida,
        //                daf = item.daf,
        //                nombre = item.nombre,
        //                total_unidades = item.total_unidades,
        //                total_a_facturar = item.total_a_facturar,
        //                condicion_pago = item.condicion_pago,
        //                uso_cfdi = item.uso_cfdi,
        //                forma_pago = item.forma_pago,
        //                fecha_entrega = item.fecha_entrega,
        //                chofer = item.chofer,
        //                estatus = item.estatus,
        //                descripcionfp = item.descripcionfp,
        //                usuario = item.usuario,
        //                Id_programacion = item.Id_programacion,
        //                FormasPagoL = formasPagoLista.ToList(),
        //                totalFormasPago = totalFormasPago,
        //                RUBRO = item.rubro
        //            });
        //        }

        //        return listadoFinal.ToList();
        //    }
        //}
        public async Task<IEnumerable<PedidoReporteListResponseDTO>> GetPedido(string pedido, string pfil)
        {
            List<PedidoReporteListResponseDTO> listadoFinal = new List<PedidoReporteListResponseDTO>();

            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                p.Add("pedido", pedido);
                p.Add("perfil", pfil);
                var listado = await cn.QueryAsync<PedidoReporteListResponseDTO>("SP_EntregADomicilio_GetPedidoVT", p, null, commandType: CommandType.StoredProcedure);

                foreach (var item in listado)
                {
                    var formasPagoLista = await cn.QueryAsync<FormasPagoPedido>("SP_FormasPagoPedidoVT", new { id = item.Id_programacion });

                    var totalFormasPago = formasPagoLista.Sum(x => x.monto);

                    listadoFinal.Add(new PedidoReporteListResponseDTO
                    {
                        pedido = item.pedido,
                        fecha_pedido = item.fecha_pedido,
                        fecha_prometida = item.fecha_prometida,
                        daf = item.daf,
                        nombre = item.nombre,
                        total_unidades = item.total_unidades,
                        total_a_facturar = item.total_a_facturar,
                        condicion_pago = item.condicion_pago,
                        uso_cfdi = item.uso_cfdi,
                        forma_pago = item.forma_pago,
                        fecha_entrega = item.fecha_entrega,
                        chofer = item.chofer,
                        estatus = item.estatus,
                        descripcionfp = item.descripcionfp,
                        usuario = item.usuario,
                        Id_programacion = item.Id_programacion,
                        FormasPagoL = formasPagoLista.ToList(),
                        totalFormasPago = totalFormasPago,
                        RUBRO=item.RUBRO
                    });
                }

                if (listadoFinal is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listadoFinal.ToList();
            }
        }
        public async Task<ApiResponseDto> ProgramaPedido(RegisterPedidoResponseDTO model)
        {
            using (var cn = _conexion.CreateConnection())
            {
                //_alerta.EnviarCorreo(115046);  //Pruebas envio del correo

                cn.Open();
                using (var tran = cn.BeginTransaction())
                {
                    try
                    {
                        //var nc = model.nota_credito == true ? 1 : 0;
                        //var depositoF = model.deposito == true ? 1 : 0;
                        //var bonoF = model.bono == true ? 1 : 0;

                        var respuesta = "Error";
                        var p = new DynamicParameters();
                        p.Add("@pedido", model.pedido);
                        //p.Add("@formapago", model.forma_pago);
                        p.Add("@fentrega", model.fecha_entrega);
                        p.Add("@chofer", model.chofer);
                        p.Add("@estatus", model.estatus);
                        //p.Add("@efectivo", model.efectivo);
                        //p.Add("@nota_credito", nc);
                        //p.Add("@deposito", depositoF);
                        //p.Add("@bono", bonoF);
                        p.Add("@Respuesta", dbType: DbType.String, direction: ParameterDirection.Output, size: 30);

                        await cn.ExecuteAsync("SP_POS_EntregADomicilio ", p, transaction: tran, commandType: CommandType.StoredProcedure);

                        respuesta = p.Get<string>("@Respuesta");
                        if (respuesta == "Ok")
                        {
                            tran.Commit();


                            if (model.estatus == "1")
                            {
                                var rubroTemp = cn.Query<RubroPedido>("select CASE WHEN P.RUBRO4 = 'SI' THEN 'Entrega a domicilio' ELSE 'Se entrega en CNF' end RUBRO,P.Pedido from [10.225.190.6].[Exactus].fonix.pedido P left join lOGISTIC.Programacion_entregas_vt V on P.pedido=V.Pedido  where V.pedido=@pedido", new { model.pedido }).First();

                                if (rubroTemp != null)
                                {
                                    if (rubroTemp.rubro == "Entrega a domicilio")
                                    {
                                        var listBono = await cn.QueryAsync<BonoFolioResponseDTO>($"select b.id_folio_forma_pago,b.usuario_solicita,a.id_programacion from lOGISTIC.Programacion_entregas_vt  a  inner join [Logistic].[forma_pago_pedido] b on (a.Id_programacion=b.id_programacion) inner join PLANES.dbo.Solicitud_NC_Fact AS S ON S.id = b.id_folio_forma_pago where a.Pedido=@pedido and b.tipo='bono'  and (Cancelado=0 or Cancelado is null)", new { model.pedido });

                                        if (listBono.Count() > 0)
                                        {
                                            var folio = cn.Query<int>("SELECT CASE WHEN MAX(Folio) IS NULL THEN 1 ELSE MAX(Folio)+1 END AS maximo FROM planes.dbo.Solicitud_NC_Fact WITH (NOLOCK)");

                                            foreach (var item in listBono)
                                            {
                                                await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Estatus='A',Tipo='NC',Folio=@folio,FechaTP=getdate(),Usuario_Solicita=@usuario,id_programacion_vt=@idprogramacion where id=@id_folio and Estatus='PVT'", new
                                                {
                                                    @id_folio = item.id_folio_forma_pago,
                                                    @usuario = item.usuario_solicita,
                                                    @folio = folio.SingleOrDefault(),
                                                    @idprogramacion=item.id_programacion
                                                });

                                            }
                                            //_alerta.EnviarCorreo(folio.SingleOrDefault());
                                        }
                                    }
                                }
                            }
                            
                            if (model.estatus == "3")
                            {
                                //and b.tipo = 'bono'
                                var listaformaPagos = await cn.QueryAsync<BonoFolioResponseDTO>($"select b.id_folio_forma_pago,b.usuario_solicita,b.tipo,b.id_programacion from lOGISTIC.Programacion_entregas_vt  a  join [Logistic].[forma_pago_pedido] b on (a.Id_programacion=b.id_programacion) inner join PLANES.dbo.Solicitud_NC_Fact AS S ON S.id = b.id_folio_forma_pago where a.Pedido=@pedido  and (Cancelado=0 or Cancelado is null)", new { model.pedido });

                                //var listBono = listaformaPagos.Where(x => x.tipo == "bono").ToList();


                                if (listaformaPagos.Count() > 0)
                                {

                                    foreach (var item in listaformaPagos)
                                    {
                                        await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Estatus='A',Tipo=NULL,Folio=NULL,FechaTP=NULL,Usuario_Solicita=NULL,id_programacion_vt=NULL where id=@id_folio", new
                                        {
                                            @id_folio = item.id_folio_forma_pago
                                        });

                                    }
                                    
                                }


                                await cn.ExecuteAsync("UPDATE PROCESOS.[Logistic].[Programacion_entregas_vt] set  Forma_pago=NULL,efectivo=NULL,deposito=NULL,nota_credito=NULL,bono=NULL where Pedido=@pedido", new
                                {
                                    model.pedido
                                });

                                await cn.ExecuteAsync("UPDATE F SET F.cancelado = 1 FROM procesos.Logistic.forma_pago_pedido AS F INNER JOIN procesos.Logistic.Programacion_entregas_vt AS P     ON F.id_programacion = P.Id_programacion WHERE P.Pedido=@pedido AND F.Cancelado = 0", new
                                {
                                    model.pedido
                                });
                            }

                        }
                        return new ApiResponseDto
                        {
                            IsSuccess = true,
                            Result = "Ok"
                        };
                    }
                    catch (Exception ex)
                    {

                        tran.Rollback();
                        throw new CustomException(HttpStatusCode.BadRequest, new
                        {
                            mensaje = "No fue posible programar pedido"
                        });
                    }

                }


            }
        }
        public async Task<IEnumerable<PedidoReporteListResponseDTO>> ReportePedidosConcluidos()
        {
            List<PedidoReporteListResponseDTO> listadoFinal = new List<PedidoReporteListResponseDTO>();

            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                var listado = await cn.QueryAsync<PedidoReporteListResponseDTO>("SP_EntregADomicilio_GetReporte_Pedidos", p, null, commandType: CommandType.StoredProcedure);

                foreach (var item in listado)
                {
                    //var formasPagoLista = cn.Query<FormasPagoPedido>($@"select fp.id_folio_forma_pago,fp.monto,fp.tipo,nc_comision from [Logistic].[forma_pago_pedido] fp left join PLANES.dbo.solicitud_nc_fact sn on (fp.id_folio_forma_pago=CONVERT(varchar,sn.id)) where fp.id_programacion =@id and (fp.cancelado=0 or fp.cancelado is null)", new { id = item.Id_programacion }).ToList();
                    var q = new DynamicParameters();
                    q.Add("id", item.Id_programacion);
                    var formasPagoLista = await cn.QueryAsync<FormasPagoPedido>("SP_EntregADomicilio_GetForma_pago_pedido", q, null, commandType: CommandType.StoredProcedure);

                    listadoFinal.Add(new PedidoReporteListResponseDTO
                    {
                        pedido = item.pedido,
                        fecha_pedido = item.fecha_pedido,
                        fecha_prometida = item.fecha_prometida,
                        daf = item.daf,
                        nombre = item.nombre,
                        total_unidades = item.total_unidades,
                        total_a_facturar = item.total_a_facturar,
                        condicion_pago = item.condicion_pago,
                        uso_cfdi = item.uso_cfdi,
                        forma_pago = item.forma_pago,
                        fecha_entrega = item.fecha_entrega,
                        chofer = item.chofer,
                        estatus = item.estatus,
                        descripcionfp = item.descripcionfp,
                        usuario = item.usuario,
                        Id_programacion = item.Id_programacion,
                        FormasPagoL = formasPagoLista.ToList(),
                        RUBRO=item.RUBRO
                    });
                }

                if (listadoFinal is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listadoFinal.ToList();
            }
        }
        public async Task<IEnumerable<PedidoReporteListResponseDTO>> GetListPedidoFormaPagoDefinida(FiltroPedidosFormaPago data)
        {
            List<PedidoReporteListResponseDTO> listadoFinal = new List<PedidoReporteListResponseDTO>();

            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                p.Add("fechaInicio", data.fechaInicio);
                p.Add("fechaFin", data.fechaFin);
                p.Add("pedido", data.pedido);
                var listado = await cn.QueryAsync<PedidoReporteListResponseDTO>("SP_EntregADomicilio_GetPedidosProgramados", p, null, commandType: CommandType.StoredProcedure);

                foreach (var item in listado)
                {
                    var formasPagoLista = cn.Query<FormasPagoPedido>($@"select id_folio_forma_pago,monto,tipo from [Logistic].[forma_pago_pedido] where id_programacion =@id and (cancelado=0 or cancelado is null)", new { id = item.Id_programacion }).ToList();

                    listadoFinal.Add(new PedidoReporteListResponseDTO
                    {
                        pedido = item.pedido,
                        fecha_pedido = item.fecha_pedido,
                        fecha_prometida = item.fecha_prometida,
                        daf = item.daf,
                        nombre = item.nombre,
                        total_unidades = item.total_unidades,
                        total_a_facturar = item.total_a_facturar,
                        condicion_pago = item.condicion_pago,
                        uso_cfdi = item.uso_cfdi,
                        forma_pago = item.forma_pago,
                        fecha_entrega = item.fecha_entrega,
                        chofer = item.chofer,
                        estatus = item.estatus,
                        estado = item.estado,
                        descripcionfp = item.descripcionfp,
                        usuario = item.usuario,
                        Id_programacion = item.Id_programacion,
                        FormasPagoL = formasPagoLista
                    });
                }

                if (listadoFinal is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listadoFinal.ToList();
            }
        }

        public async Task<IEnumerable<PedidoReporteListResponseDTO>> GetListPedidoReporte(FiltroReporte data)
        {
            List<PedidoReporteListResponseDTO> listadoFinal = new List<PedidoReporteListResponseDTO>();

            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                p.Add("chofer", data.chofer);
                p.Add("fecha", data.fecha);
                var listado = await cn.QueryAsync<PedidoReporteListResponseDTO>("SP_EntregADomicilio_GetReporte_Pedidos", p, null, commandType: CommandType.StoredProcedure);

                foreach (var item in listado)
                {
                    var q = new DynamicParameters();
                    q.Add("id", item.Id_programacion);
                    var formasPagoLista =  cn.Query<FormasPagoPedido>("SP_EntregADomicilio_GetForma_pago_pedido", q, null, commandType: CommandType.StoredProcedure);

                    //var formasPagoLista = cn.Query<FormasPagoPedido>($@"select id_folio_forma_pago,monto,tipo from [Logistic].[forma_pago_pedido] where id_programacion =@id and (cancelado=0 or cancelado is null)", new { id = item.Id_programacion }).ToList();

                    listadoFinal.Add(new PedidoReporteListResponseDTO
                    {
                        pedido = item.pedido,
                        fecha_pedido = item.fecha_pedido,
                        fecha_prometida = item.fecha_prometida,
                        daf = item.daf,
                        nombre = item.nombre,
                        total_unidades = item.total_unidades,
                        total_a_facturar = item.total_a_facturar,
                        condicion_pago = item.condicion_pago,
                        uso_cfdi = item.uso_cfdi,
                        forma_pago = item.forma_pago,
                        fecha_entrega = item.fecha_entrega,
                        chofer = item.chofer,
                        estatus = item.estatus,
                        descripcionfp = item.descripcionfp,
                        usuario = item.usuario,
                        Id_programacion = item.Id_programacion,
                        FormasPagoL = formasPagoLista.ToList()
                    });
                }

                if (listadoFinal is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listadoFinal.ToList();
            }
        }

        public async Task<IEnumerable<PedidoReporteListResponseDTO>> GetListPedidoVT()
        {
            List<PedidoReporteListResponseDTO> listadoFinal = new List<PedidoReporteListResponseDTO>();

            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();
                var p = new DynamicParameters();  //SP_EntregADomicilio_GetPedidosVT
                var listado = await cn.QueryAsync<PedidoReporteListResponseDTO>("SP_EntregADomicilio_GetPedidosVT", p, null, commandType: CommandType.StoredProcedure);

                foreach (var item in listado)
                {
                    var formasPagoLista = await cn.QueryAsync<FormasPagoPedido>("SP_FormasPagoPedidoVT", new { id = item.Id_programacion }, commandType: CommandType.StoredProcedure);


                    var totalFormasPago = formasPagoLista.Sum(x => x.monto);

                    listadoFinal.Add(new PedidoReporteListResponseDTO
                    {
                        pedido = item.pedido,
                        fecha_pedido = item.fecha_pedido,
                        fecha_prometida = item.fecha_prometida,
                        daf = item.daf,
                        nombre = item.nombre,
                        total_unidades = item.total_unidades,
                        total_a_facturar = item.total_a_facturar,
                        condicion_pago = item.condicion_pago,
                        uso_cfdi = item.uso_cfdi,
                        forma_pago = item.forma_pago,
                        fecha_entrega = item.fecha_entrega,
                        chofer = item.chofer,
                        estatus = item.estatus,
                        descripcionfp = item.descripcionfp,
                        usuario = item.usuario,
                        Id_programacion = item.Id_programacion,
                        FormasPagoL = formasPagoLista.ToList(),
                        totalFormasPago = totalFormasPago,
                        RUBRO=item.RUBRO
                    });
                }

                if (listadoFinal.Count == 0)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listadoFinal.ToList();
            }
        }
        public async Task<IEnumerable<SolicitudesNCDTO>> GetListBonosNC(string cliente)
        {
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                p.Add("cliente", cliente);
                var listado = await cn.QueryAsync<SolicitudesNCDTO>("SP_EntregADomicilio_GetBonosNC", p, null, commandType: CommandType.StoredProcedure);


                if (listado is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listado.ToList();
            }
        }

        public async Task<IEnumerable<SolicitudesNotaCreditoDTO>> GetListNotaCreditoNC(string cliente)
        {
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                p.Add("cliente", cliente);
                var listado = await cn.QueryAsync<SolicitudesNotaCreditoDTO>("SP_EntregADomicilio_GetNotaCreditoNC", p, null, commandType: CommandType.StoredProcedure);


                if (listado is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listado.ToList();
            }
        }
        public async Task<IEnumerable<SolicitudesNotaCreditoDTO>> GetListDepositos(string cliente)
        {
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                p.Add("cliente", cliente);
                var listado = await cn.QueryAsync<SolicitudesNotaCreditoDTO>("SP_EntregADomicilio_GetDepositos", p, null, commandType: CommandType.StoredProcedure);


                if (listado is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listado.ToList();
            }
        }
        public async Task<IEnumerable<PedidoResponseDTO>> GetListPedidosVT()
        {
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                var listado = await cn.QueryAsync<PedidoResponseDTO>("SP_EntregADomicilio_GetPedidosVT", p, null, commandType: CommandType.StoredProcedure);


                if (listado is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listado.ToList();
            }
        }

        public async Task<ApiResponseDto> AsignaFormaPagoPedido(RegistraFormaPagoPedido model)
        {
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();
                using (var tran = cn.BeginTransaction())
                {
                    try
                    {
                        decimal totalEfectivo = 0;
                        decimal totalBono = 0;
                        decimal totalNC = 0;

                        if (model.ListMetodoPago.Count > 0)
                        {
                            foreach (var item in model.ListMetodoPago)
                            {
                                if (item.tipo == "efectivo")
                                {
                                    totalEfectivo = totalEfectivo + Convert.ToDecimal(item.monto);
                                }
                                //if (item.tipo == "bono")
                                //{
                                //    totalBono = totalBono + Convert.ToInt16(item.monto);
                                //}
                                if (item.tipo == "nc")
                                {
                                    totalNC = totalNC + Convert.ToInt16(item.monto);
                                }


                            }
                        }
                        //estatus: 4 se entrega en CNF
                        var respuesta = "Error";
                        var p = new DynamicParameters();
                        p.Add("@pedido", model.pedido);
                        p.Add("@total_pedido", model.total_a_facturar);
                        p.Add("@forma_pago", model.forma_pago);
                        p.Add("@totalEfectivo", totalEfectivo);
                        p.Add("@totalBono", totalBono);
                        p.Add("@totalNC", totalNC);
                        p.Add("@estatus", model.estatus);
                        p.Add("@rubro", model.rubro);


                        p.Add("@Respuesta", dbType: DbType.String, direction: ParameterDirection.Output, size: 30);
                       // p.Add("@Id_programacion", dbType: DbType.Int32, direction: ParameterDirection.Output, size: 30);
                        await cn.ExecuteAsync("SP_POS_FormasPagoEntregADomicilio", p, transaction: tran, commandType: CommandType.StoredProcedure);

                        respuesta = p.Get<string>("@Respuesta");
                        //var idProgramacion = p.Get<string>("@Id_programacion");
                        if (respuesta == "Ok")
                        {
                            tran.Commit();

                            var idProgramacion = await cn.QueryFirstAsync<int>($"select Id_programacion from Procesos.lOGISTIC.Programacion_entregas_vt where Pedido=@pedido", new { model.pedido });

                            //inicio cambios

                            //int cantidadDeTipos = model.ListMetodoPago.Select(p => p.tipo).Distinct().Count();
                            int cantidadDeTipos = model.ListMetodoPago.Select(p => p.tipo != "efectivo").Count();

                            var ultimoObjeto = model.ListMetodoPago.LastOrDefault();

                            //if (cantidadDeTipos == 1 && model.ListMetodoPago[0].tipo == "bono")
                            if ((cantidadDeTipos == 1 && model.ListMetodoPago[0].tipo == "bono") || (cantidadDeTipos > 1 && ultimoObjeto.tipo== "bono"))
                            {
                                // Proceso para un solo tipo y que sea bono


                                decimal totalBonoDividir = 0;
                                //var ultimoObjeto = model.ListMetodoPago.LastOrDefault();
                                if (model.ListMetodoPago.Count > 0)
                                {

                                    foreach (var item in model.ListMetodoPago)
                                    {
                                        if (item.tipo != "efectivo")
                                        {
                                            totalBonoDividir = totalBonoDividir + Convert.ToInt16(item.monto);
                                        }
                                    }
                                }

                                var total_pedido = cn.Query<decimal>("select round(P.TOTAL_A_FACTURAR,2) from [10.225.190.6].[Exactus].fonix.pedido P left join Procesos.lOGISTIC.Programacion_entregas_vt V on P.pedido=V.Pedido  where  V.Id_programacion=@idp", new { idp=idProgramacion }).First();

                                if (totalBonoDividir > total_pedido)
                                {
                                    await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Monto=@monto  where id=@id_folio and Estatus='A' and folio is null", new
                                    {
                                        @id_folio = ultimoObjeto.id_folio_forma_pago,
                                        @monto = totalBonoDividir - total_pedido
                                    });

                                    //obtenemos los datos del cliente bono que se va a dividir
                                    var datac = cn.Query<ClienteBonoParcial>("select cliente, round(Monto_original,2) from PLANES.dbo.Solicitud_NC_Fact where id=@id", new { id = ultimoObjeto.id_folio_forma_pago }).First();

                                    //construimos el objeto que vamos a insertar
                                    await cn.ExecuteAsync("INSERT INTO PLANES.dbo.Solicitud_NC_Fact(cliente, descPlan, monto, createdate, estatus, fechaCom, fecha_registro, id_programacion_vt) VALUES (@cliente, @descripcion, @monto, getdate(),'PVT',getdate(),getdate(),@id_programacion)", new
                                    {
                                        datac.cliente,
                                        @descripcion = ultimoObjeto.descPlan + " original " + datac.monto_original.ToString(),
                                        @monto = ultimoObjeto.monto - (totalBonoDividir - total_pedido),
                                        @id_programacion = idProgramacion

                                    });


                                    var nuevofolioBono = cn.Query<int>("select id from PLANES.dbo.Solicitud_NC_Fact where id_programacion_vt=@id_programacion", new { id_programacion = idProgramacion }).First();


                                    await cn.ExecuteAsync("INSERT INTO Procesos.Logistic.forma_pago_pedido( id_programacion,id_folio_forma_pago,monto,tipo,usuario_solicita)         VALUES (@id_programacion, @id_folio_forma_pago,@monto, @tipo, @usuario)", new
                                    {
                                        @id_programacion = idProgramacion,
                                        @id_folio_forma_pago = nuevofolioBono,
                                        @monto = ultimoObjeto.monto - (totalBonoDividir - total_pedido),
                                        @tipo=ultimoObjeto.tipo,
                                        model.usuario,

                                    });

                                    //removemos el ultimo elemento del array
                                    model.ListMetodoPago.RemoveAt(model.ListMetodoPago.Count - 1);
                                }
                            }
                            // fin cambios

                            if (model.ListMetodoPago.Count > 0)
                            {
                                foreach (var item in model.ListMetodoPago)
                                {
                                    await cn.ExecuteAsync("INSERT INTO Procesos.Logistic.forma_pago_pedido( id_programacion,id_folio_forma_pago,monto,tipo,usuario_solicita)         VALUES (@id_programacion, @id_folio_forma_pago,@monto, @tipo, @usuario)", new
                                    {
                                        @id_programacion = idProgramacion,
                                        @id_folio_forma_pago = item.id_folio_forma_pago,
                                        item.monto,
                                        item.tipo,
                                        model.usuario,

                                    });
                                    if (item.tipo == "bono")
                                    {
                                        await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Estatus='PVT', id_programacion_vt=@id_programacion where  Folio is null and NC_Comision is null and Estatus='A' and id=@id_folio_forma_pago ", new { @id_folio_forma_pago = item.id_folio_forma_pago, @id_programacion = idProgramacion });
                                    }
                                }
                            }
                            if (model.rubro == "Se entrega en CNF" || model.estatus=="1")
                            {

                                var listBono = await cn.QueryAsync<BonoFolioResponseDTO>($"select b.id_folio_forma_pago,b.usuario_solicita from Procesos.lOGISTIC.Programacion_entregas_vt  a  inner join Procesos.Logistic.forma_pago_pedido b on (a.Id_programacion=b.id_programacion) inner join PLANES.dbo.Solicitud_NC_Fact AS S ON S.id = b.id_folio_forma_pago where a.Pedido=@pedido and b.tipo='bono'  and (b.Cancelado=0 or b.Cancelado is null) AND S.Folio is null and S.Estatus='PVT' ", new { model.pedido });

                                if (listBono.Count() > 0)
                                {
                                    var folio = cn.Query<int>("SELECT CASE WHEN MAX(Folio) IS NULL THEN 1 ELSE MAX(Folio)+1 END AS maximo FROM planes.dbo.Solicitud_NC_Fact WITH (NOLOCK)");

                                    foreach (var item in listBono)
                                    {
                                        await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Estatus='A',Tipo='NC',Folio=@folio,FechaTP=getdate(),Usuario_Solicita=@usuario, id_programacion_vt=@id_programacion where id=@id_folio and Estatus='PVT'", new
                                        {
                                            @id_folio = item.id_folio_forma_pago,
                                            @usuario = item.usuario_solicita,
                                            @folio = folio.SingleOrDefault(),
                                            @id_programacion = idProgramacion
                                        });

                                    }
                                   // _alerta.EnviarCorreo(folio.SingleOrDefault());
                                }
                            }

                            //tran.Commit();
                        }


                        

                        return new ApiResponseDto
                        {
                            IsSuccess = true,
                            Result = "Ok"
                        };
                    }
                    catch (Exception ex)
                    {

                        tran.Rollback();
                        throw new CustomException(HttpStatusCode.BadRequest, new
                        {
                            mensaje = "No fue posible programar pedido"
                        });
                    }

                }


            }
        }


        public async Task<ApiResponseDto> EditaFormaPagoPedido(FormasPagosDto request)
        {
            DataTable? listaFormasPagosTable = null;
            using (var cn = _conexion.CreateConnection())
            {
                try
                {
                    //inicio cambios
                    var idProgramacionTemp = request.FormasPagoLista[0].id_programacion;

                    //int cantidadDeTipos = request.FormasPagoLista.Select(p => p.tipo).Distinct().Count();
                    int cantidadDeTipos = request.FormasPagoLista.Select(p => p.tipo != "efectivo").Count();

                    var ultimoObjeto = request.FormasPagoLista.LastOrDefault();

                    if ((cantidadDeTipos == 1 && request.FormasPagoLista[0].tipo == "bono") || (cantidadDeTipos > 1 && ultimoObjeto.tipo == "bono"))
                    {
                        // Proceso para un solo tipo y que sea bono


                        decimal totalBono = 0;
                        
                        if (request.FormasPagoLista.Count > 0)
                        {

                            foreach (var item in request.FormasPagoLista)
                            {
                                if (item.tipo != "efectivo")
                                {
                                    totalBono = totalBono + Convert.ToInt16(item.monto);
                                }
                            }
                        }

                        var total_pedido = cn.Query<FacturaBono>("select top 1 round(P.TOTAL_A_FACTURAR,2) as total,isnull(id_programacion_vt,0) as id_programacion_vt from [10.225.190.6].[Exactus].fonix.pedido P left join procesos.lOGISTIC.Programacion_entregas_vt V on P.pedido=V.Pedido left join planes.dbo.Solicitud_NC_Fact bn on (V.Id_programacion=bn.id_programacion_vt) where  V.Id_programacion=@id_programacion", new { request.FormasPagoLista[0].id_programacion }).First();

                        if (totalBono > total_pedido.total)
                        {
                            // 1 bono y se va a dividir cancelar los anteriores bonos ingresados
                            if (request.FormasPagoLista.Count==1) 
                            {
                                await cn.ExecuteAsync("update a set a.estatus = 'A' from PLANES.dbo.Solicitud_NC_Fact as a join Logistic.forma_pago_pedido as b on a.id=b.id_folio_forma_pago where b.id_programacion=@idProgramacion and b.tipo = 'bono' and b.Cancelado=0 and a.Estatus='PVT'", new
                                {
                                    @idProgramacion =ultimoObjeto.id_programacion
                                });
                            }

                            if(ultimoObjeto.id_programacion == total_pedido.id_programacion_vt)
                            {
                                await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Monto=@monto  where id=@id_folio and Estatus='PVT' and folio is null", new
                                {
                                    @id_folio = ultimoObjeto.id_folio_forma_pago,
                                    @monto = totalBono - total_pedido.total
                                });
                            }
                            else
                            {
                                await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Monto=@monto  where id=@id_folio and Estatus='A' and folio is null", new
                                {
                                    @id_folio = ultimoObjeto.id_folio_forma_pago,
                                    @monto = totalBono - total_pedido.total
                                });
                            }
                                

                            //obtenemos los datos del cliente bono que se va a dividir
                            var datac = cn.Query<ClienteBonoParcial>("select cliente,Monto_original from PLANES.dbo.Solicitud_NC_Fact where id=@id", new { id = ultimoObjeto.id_folio_forma_pago }).First();

                            //construimos el objeto que vamos a insertar
                            await cn.ExecuteAsync("INSERT INTO PLANES.dbo.Solicitud_NC_Fact(cliente,descPlan,monto,createdate,estatus,fechaCom, fecha_registro, id_programacion_vt) " +
                                " VALUES (@cliente, @descripcion, @monto,getdate(),'PVT',getdate(),getdate(),@idProgramacion) ", new
                            {
                                datac.cliente,
                                @descripcion = ultimoObjeto.clave + " original " + datac.monto_original.ToString(),
                                @monto = ultimoObjeto.monto - (totalBono - total_pedido.total),
                                @idProgramacion=ultimoObjeto.id_programacion

                            });
                            var idGenerado = cn.Query<int>("select max(id) from PLANES.dbo.Solicitud_NC_Fact").First();

                            await cn.ExecuteAsync("INSERT INTO Procesos.Logistic.forma_pago_pedido( id_programacion,id_folio_forma_pago,monto,tipo,usuario_solicita)   " +
                                "  VALUES (@id_programacion, @id_folio_forma_pago,@monto, @tipo, @usuario)", new
                            {
                                @id_programacion = ultimoObjeto.id_programacion,
                                @id_folio_forma_pago = idGenerado,
                                @monto = ultimoObjeto.monto - (totalBono - total_pedido.total),
                                @tipo = ultimoObjeto.tipo,
                                @usuario=ultimoObjeto.usuario_solicita,

                            });
                            var idpagoGenerado = cn.Query<int>("select max(id_forma_pago) from Procesos.Logistic.forma_pago_pedido").First();

                            //removemos el ultimo elemento del array
                            request.FormasPagoLista.RemoveAt(request.FormasPagoLista.Count - 1);
                            //Agregamos el elemento insertado que se particiono

                            // 1. Creas el objeto con tus variables (idgenera y descri_venta)
                            var nuevoElemento = new FormaPagos
                            {
                                id_forma_pago=idpagoGenerado,
                                id_programacion= ultimoObjeto.id_programacion,
                                id_folio_forma_pago= idGenerado.ToString(),
                                clave= "",
                                monto=ultimoObjeto.monto - (totalBono - total_pedido.total),
                                tipo= ultimoObjeto.tipo, 
                                usuario_solicita=ultimoObjeto.usuario_solicita
                            };

                            // 2. Lo agregas
                            request.FormasPagoLista.Add(nuevoElemento);

                        }
                    }
                    // fin cambios


                        //
                    if (request.FormasPagoLista.Count > 0){

                        request.FormasPagoLista.ForEach(x => x.clave = "");
                        listaFormasPagosTable = ToDataTable(request.FormasPagoLista!);
                        cn.Open();
                        var p = new DynamicParameters();
                        p.Add("@TablaFormaPago", listaFormasPagosTable, DbType.Object);

                        await cn.ExecuteAsync("SP_AgregarFormasPagoPedidoVT", p, null, null,
                            commandType: CommandType.StoredProcedure);
                    }

                    var rubroTemp = cn.Query<RubroPedido>("select CASE WHEN P.RUBRO4 = 'SI' THEN 'Entrega a domicilio' ELSE 'Se entrega en CNF' end RUBRO,P.Pedido,V.estatus from [10.225.190.6].[Exactus].fonix.pedido P left join lOGISTIC.Programacion_entregas_vt V on P.pedido=V.Pedido  where V.Id_programacion=@id_programacion", new { @id_programacion=idProgramacionTemp }).First();

                        if (rubroTemp.rubro == "Se entrega en CNF" || rubroTemp.estatus=="1")
                        {

                            var listBono = await cn.QueryAsync<BonoFolioResponseDTO>($"select b.id_folio_forma_pago,b.usuario_solicita from lOGISTIC.Programacion_entregas_vt  a  inner join [Logistic].[forma_pago_pedido] b on (a.Id_programacion=b.id_programacion) inner join PLANES.dbo.Solicitud_NC_Fact AS S ON S.id = b.id_folio_forma_pago where a.Pedido=@pedido and b.tipo='bono'  and (b.Cancelado=0 or b.Cancelado is null) AND S.Folio is null and S.Estatus='PVT' ", new { rubroTemp.pedido });

                            if (listBono.Count() > 0)
                            {
                                var folio = cn.Query<int>("SELECT CASE WHEN MAX(Folio) IS NULL THEN 1 ELSE MAX(Folio)+1 END AS maximo FROM planes.dbo.Solicitud_NC_Fact WITH (NOLOCK)");

                                foreach (var item in listBono)
                                {
                                    await cn.ExecuteAsync("UPDATE PLANES.dbo.Solicitud_NC_Fact set Estatus='A',Tipo='NC',Folio=@folio,FechaTP=getdate(),Usuario_Solicita=@usuario,  id_programacion_vt=@id_programacion where id=@id_folio and Estatus='PVT'", new
                                    {
                                        @id_folio = item.id_folio_forma_pago,
                                        @usuario = item.usuario_solicita,
                                        @folio = folio.SingleOrDefault(),
                                        @id_programacion = idProgramacionTemp
                                    });

                                }
                                //_alerta.EnviarCorreo(folio.SingleOrDefault());
                            }
                        }
                    

                    return new ApiResponseDto
                    {
                        IsSuccess = true,
                        Result = "Ok"
                    };
                }
                catch (Exception ex)
                {

                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No fue posible programar pedido"
                    });
                }

            }

        }

        private DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Obtiene todas las propiedades
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            { //Setea nombre de colimnas y propiedas
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                { //inserta propiedades u valores de los rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            //retorna datatable
            return dataTable;
        }
        public async Task<IEnumerable<FormasPagoPedido>> GetFPPedido(int Id_programacion)
        {
            //List<FormasPagoPedido> listadoFinal = new List<FormasPagoPedido>();

            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var listadoFinal = await cn.QueryAsync<FormasPagoPedido>("SP_FormasPagoPedidoVT", new { id = Id_programacion });

                

                if (listadoFinal is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listadoFinal.ToList();
            }
        }

        public async Task<IEnumerable<FormasPagoPedidoDTO>> GetListFormasPagoPedidoPrograma(string IdProgramacion)
        {
            using (var cn = _conexion.CreateConnection())
            {
                cn.Open();

                var p = new DynamicParameters();
                p.Add("pedido", IdProgramacion);
                var listado = await cn.QueryAsync<FormasPagoPedidoDTO>("SP_Forma_pago_pedido_agrupado", p, null, commandType: CommandType.StoredProcedure);


                if (listado is null)
                {
                    throw new CustomException(HttpStatusCode.BadRequest, new
                    {
                        mensaje = "No se encontraron pedidos"
                    });
                }
                return listado.ToList();
            }
        }

    }
}
