import api from "@/config/apiConfig";
import type { Pedido, Chofer, PedidoForm, SolicitudesNC, NotaCreditoDAF, PedidoReporte,FormaPagoPedido } from "@/types";
import type { FormaPagoList } from "@/types/pedidos";

export class PedidoService {
    static async obtenerPedidosCVT() {
        const { data } = await api.get<PedidoReporte[]>('EntregasDomicilio/PedidosEntregadosVT');
        //console.log(data);
        return data;
    }
    static async obtenerPedidos() {
        const { data } = await api.get<Pedido[]>('EntregasDomicilio/LisPedidos');
        //console.log(data);
        return data;
    }
    static async obtenerPedidoVTM(pedido: string,perfil:string) {
        const { data } = await api.get<PedidoReporte[]>('EntregasDomicilio/PedidoVT?pedido=' + pedido+'&pfil='+perfil);
        //console.log(data);
        return data;
    }
    static async obtenerListChofer() {
        const { data } = await api.get<Chofer[]>('EntregasDomicilio/LisChofer');
        return data;
    }
    static async guardarProgramacionPedido(form: PedidoForm) {
        try {
            await api.post('EntregasDomicilio/ProgramarPedido', form);
        } catch (error) {
            //console.log(error)
        }
    }
    static async obtenerPedidosFormaPago(fechaInicio:string,fechaFin:string,pedidoB:string) {
        const { data } = await api.get<PedidoReporte[]>('EntregasDomicilio/PedidosConFormaPago?fechaInicio=' + fechaInicio + '&fechaFin=' + fechaFin + '&pedido='+pedidoB+'');
        //console.log(data);
        return data;
    }
    static async obtenerReportePedidos(chofer: string, fecha: string) {
        const { data } = await api.get<PedidoReporte[]>('EntregasDomicilio/PedidosReporte?chofer=' + chofer + '&fecha=' + fecha + '');
        //console.log(data);
        return data;
    }
    static async GetListPedidosFacturar() {
        const { data } = await api.get<PedidoReporte[]>('EntregasDomicilio/GetListPedidosEntregadosVT');
        //console.log(data);
        return data;
    }
    
    static async obtenerPedidosVT() {
        //debugger
        const { data } = await api.get<Pedido[]>('EntregasDomicilio/LisPedidosVT');
        //console.log(data);
        return data;
    }

    static async obtenerBonosDAF(cliente: string) {
        const { data } = await api.get<SolicitudesNC[]>('EntregasDomicilio/BonosNC?cliente=' + cliente + '');
        //console.log(data);
        return data;
    }
    static async obtenerNotaCreditoDAF(cliente: string) {
        const { data } = await api.get<NotaCreditoDAF[]>('EntregasDomicilio/NotaCreditoNC?cliente=' + cliente + '');
        //console.log(data);
        return data;
    }
    static async obtenerDepositosDAF(cliente: string) {
        const { data } = await api.get<NotaCreditoDAF[]>('EntregasDomicilio/DepositosDAF?cliente=' + cliente + '');
        //console.log(data);
        return data;
    }

    static async guardarFormaPagoPedido(form: any) {
        try {
            await api.post('EntregasDomicilio/AsignaFormasPagoPedido', form);
        } catch (error) {
            //console.log(error)
        }
    }

    static async guardarFormaPagosLista(request: FormaPagoList) {
        try {
            await api.post('EntregasDomicilio/ActualizaFormaPagoPedido', request);
        } catch (error) {
            //console.log(error)
        }
    }

    static async obtenerFormasPagoPedido(IdProgramacion: string) {
        const { data } = await api.get<FormaPagoPedido[]>('EntregasDomicilio/FormasPagoPedido?IdProgramacion=' + IdProgramacion + '');
        //console.log(data);
        return data;
    }
}