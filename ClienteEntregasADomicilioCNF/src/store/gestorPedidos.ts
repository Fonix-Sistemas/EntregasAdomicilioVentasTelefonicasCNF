import { ref } from "vue";
import {defineStore} from "pinia";
import { PedidoService } from "@/services/PedidoService";
import type { NotaCreditoDAF, SolicitudesNC } from "@/types";

export const useGestorPedidos = defineStore('pedidosStore', () => {
    const BonosDisponibles = ref<SolicitudesNC[]>([]);
    const NotaCreditoDisponibles = ref<NotaCreditoDAF[]>([]);
    const DepositosDisponibles = ref<NotaCreditoDAF[]>([]);

    const cargarPagos = (cliente:string) => {
        PedidoService.obtenerBonosDAF(cliente).then(res => {
            BonosDisponibles.value = res;
        });

        PedidoService.obtenerNotaCreditoDAF(cliente).then(res => {
            NotaCreditoDisponibles.value = res;
        });

        PedidoService.obtenerDepositosDAF(cliente).then(res => {
            DepositosDisponibles.value = res;
        });
    }

    return {
        BonosDisponibles,
        NotaCreditoDisponibles,
        DepositosDisponibles,
        cargarPagos
    }
})