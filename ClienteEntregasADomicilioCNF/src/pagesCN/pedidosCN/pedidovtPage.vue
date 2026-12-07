<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { format } from "date-fns";
import { FilterMatchMode } from '@primevue/core/api';
import type { Pedido, Chofer, PedidoForm,formapagoRequestSchema, PedidoReporte } from '@/types';
import PedidoFPModal from '@/components/pedidoVT/PedidoFPModal.vue';
import { PedidoService } from '@/services/PedidoService';
import { useToast } from 'primevue/usetoast';
import { formatDate } from '@/utils/formatDate';
import { formatMoney, formatNumber } from '@/utils/formatNumbers';

const toast = useToast();
const storePedido = useGestorPedidos()

//const Pedidos = ref<Pedido[]>([]); 
const Pedidos = ref<PedidoReporte[]>([]);
const Choferes = ref<Chofer[]>([]);
const filters = ref({
    'global': { value: null, matchMode: FilterMatchMode.CONTAINS }
});
const pedidoB=ref('');
const perfil=ref('');
const isModalVisible = ref(false);
const modalMode = ref<'create' | 'edit'>('create');
const selectPedido = ref<PedidoReporte | null>();
const usuarioLS=ref(JSON.parse(localStorage.getItem("usuario")!));
import type { FormSubmitEvent } from '@primevue/forms';
import { useGestorPedidos } from '@/store/gestorPedidos';
import type { FormaPagoList } from '@/types/pedidos';
onMounted(async () => {
    //await onLoad(); // no corremos onload por que inicialmente no tenemos un pedido a consultar
});

const onLoad = async () => {
    await PedidoService.obtenerPedidoVTM(pedidoB.value,perfil.value).then(res => {
        if(usuarioLS.value.id_perfil===7){
            Pedidos.value = res.filter(datos=>datos.usuario== usuarioLS.value.usuario );
        }else{
            Pedidos.value = res;
        }
        //console.log( Pedidos.value);
    });

    await PedidoService.obtenerListChofer().then(res => {
        Choferes.value = res;
        //console.log(Choferes.value);
    });
}

/* const openCreateModal = () => {
    modalMode.value = 'create';
    selectEncuesta.value = null;
    isModalVisible.value = true;
} */

const openEditModal = (data: PedidoReporte) => {
    storePedido.cargarPagos(data.daf);
    
    modalMode.value = 'create';
    selectPedido.value = data;
    isModalVisible.value = true;
}

const handleSave = async (listaFormasPago: any) => {
    if (modalMode.value === 'create') {

        let request:FormaPagoList = {
            formasPagoLista: listaFormasPago
        }

        await PedidoService.guardarFormaPagosLista(request).then(res => {
            toast.add({ severity: 'success', summary: 'Correcto', detail: 'Pedido programado correctamente', life: 3000 });
            onLoad();
        });

    } else {

    }
}


const confirmDeleteProduct = (data: any) => {

}

const onSubmit = async ({  values}: FormSubmitEvent) => { 
    perfil.value=usuarioLS.value.id_perfil;
    await PedidoService.obtenerPedidoVTM(pedidoB.value,perfil.value).then(res => {
        Pedidos.value = res;
        //console.log( Pedidos.value);
    }); 
}

</script>

<template>
    <div class="card">
        <div class="font-semibold text-2xl mb-4">
            Modificar formas de pago Pedido.
        </div>

        <!-- <Button label="Crear Nuevo Registro" icon="pi pi-plus" @click="openCreateModal" /> -->
        <div class="flex">
            <Form class="flex flex-col gap-4" @submit="onSubmit" >
                <div class="flex flex-wrap items-start gap-4">

                    <FormField v-slot="$field" name="fecha" class="flex flex-col-2 gap-1" >
                        <label for="fecha" class="block font-bold mt-3">Pedido</label>
                        <InputText  placeholder="Numero ME3-00000..." v-model="pedidoB"/>
                    </FormField>
                    
                    <div class="grid grid-cols-3 gap-3">
                        <Button type="submit" label="Buscar"/>
                    </div>
                </div>
            </Form>
        </div>
        <DataTable ref="dt" :value="Pedidos" dataKey="pedido" :paginator="true" :rows="10" :filters="filters"
            paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink CurrentPageReport RowsPerPageDropdown"
            :rowsPerPageOptions="[5, 10, 25]"
            currentPageReportTemplate="Vista {first} al {last} de {totalRecords} pedidos">
            
            <Column field="pedido" header="Pedido" sortable style="min-width: 2rem"></Column>
            <Column field="fecha_pedido" header="Fecha pedido" sortable style="min-width: 12rem">
                <template #body="slotProps">
                    {{ formatDate(slotProps.data.fecha_pedido) }}
                </template>
            </Column>
            <Column field="daf" header="DAF" sortable style="min-width: 2rem"></Column>
            <Column field="nombre" header="Nombre" sortable style="min-width: 2rem"></Column>
            <Column field="total_unidades" header="Total unidades" sortable style="min-width: 2rem">
                <template #body="slotProps">
                    {{ formatNumber(slotProps.data.total_unidades) }}
                </template>
            </Column>
            <Column field="total_a_facturar" header="Total a facturar" sortable style="min-width: 2rem">
                 <template #body="slotProps">
                    {{ formatMoney(slotProps.data.total_a_facturar) }}
                </template>
            </Column>

            <Column :exportable="false" style="min-width: 12rem">
                <template #body="slotProps">
                    <Button icon="pi pi-truck" outlined rounded class="mr-2" @click="openEditModal(slotProps.data)" />
                    <!-- <Button icon="pi pi-trash" outlined rounded severity="danger" @click="confirmDeleteProduct(slotProps.data)" /> -->
                </template>
            </Column>

        </DataTable>
        <PedidoUpdateFPModal :visible="isModalVisible" :perfil="perfil" :mode="modalMode" :Pedido="selectPedido!" :choferes="Choferes!"
            @update:visible="isModalVisible = $event" @save="handleSave($event)" />
    </div>
</template>
