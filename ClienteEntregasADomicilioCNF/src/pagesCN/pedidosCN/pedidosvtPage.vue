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

//const Pedidos = ref<Pedido[]>([]); 
const Pedidos = ref<PedidoReporte[]>([]);
const Choferes = ref<Chofer[]>([]);
const filters = ref({
    'global': { value: null, matchMode: FilterMatchMode.CONTAINS }
});

const isModalVisible = ref(false);
const modalMode = ref<'create' | 'edit'>('create');
const selectPedido = ref<PedidoReporte | null>();
const usuarioLS=ref(JSON.parse(localStorage.getItem("usuario")!));
onMounted(async () => {
    await onLoad();
});

const onLoad = async () => {
    await PedidoService.obtenerPedidosCVT().then(res => {
    //await PedidoService.obtenerPedidosVT().then(res => {
        //Pedidos.value = res;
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
    modalMode.value = 'create';
    selectPedido.value = data;
    isModalVisible.value = true;
}

const handleSave = async (dataFP: any) => {
    if (modalMode.value === 'create') {
        console.log(dataFP)

        await PedidoService.guardarFormaPagoPedido(dataFP).then(res => {
            toast.add({ severity: 'success', summary: 'Correcto', detail: 'Pedido programado correctamente', life: 3000 });
            onLoad();
        });

    } else {

    }
}


const confirmDeleteProduct = (data: any) => {

}
</script>

<template>
    <div class="card">
        <div class="font-semibold text-2xl mb-4">
            Pedidos para entrega con logística.
        </div>

        <!-- <Button label="Crear Nuevo Registro" icon="pi pi-plus" @click="openCreateModal" /> -->

        <DataTable ref="dt" :value="Pedidos" dataKey="pedido" :paginator="true" :rows="10" :filters="filters"
            paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink CurrentPageReport RowsPerPageDropdown"
            :rowsPerPageOptions="[5, 10, 25]"
            currentPageReportTemplate="Vista {first} al {last} de {totalRecords} pedidos">
            <template #header>
                <div class="flex flex-wrap gap-2 items-center justify-between">
                    <IconField>
                        <InputIcon>
                            <i class="pi pi-search" />
                        </InputIcon>
                        <InputText v-model="filters['global'].value" placeholder="Buscar..." />
                    </IconField>
                </div>
            </template>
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
        <PedidoFPModal :visible="isModalVisible" :mode="modalMode" :Pedido="selectPedido!" :choferes="Choferes!"
            @update:visible="isModalVisible = $event" @save="handleSave($event)" />
    </div>
</template>
