<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { format } from "date-fns";
import { FilterMatchMode } from '@primevue/core/api';
import { EncuestaService } from '@/services/EncuestaService';
import type { Encuesta } from '@/types';
import EncuestaRegistroModal from '@/components/encuesta/EncuestaRegistroModal.vue';

const encuestas = ref<Encuesta[]>([]);
const filters = ref({
    'global': { value: null, matchMode: FilterMatchMode.CONTAINS }
});

const isModalVisible = ref(false);
const modalMode = ref<'create' | 'edit'>('create');
const selectEncuesta = ref<Encuesta | null>();

onMounted(async() => {
    await onLoad();
});

const onLoad = async () => {
    await EncuestaService.obtenerEncuestas().then(res => {
        encuestas.value = res;
    });
}

const openCreateModal = () => {
    modalMode.value = 'create';
    selectEncuesta.value = null;
    isModalVisible.value = true;
}

const openEditModal = (data:Encuesta) => {
    modalMode.value = 'edit';
    selectEncuesta.value = {...data};
    isModalVisible.value = true;
}

const handleSave = async(encuesta:any) => {
    if(modalMode.value === 'create'){
        console.log('crear', encuesta)
        encuesta.fechaInicio = format(encuesta.fechaInicio, 'yyyy-MM-dd');
        encuesta.fechaFin = format(encuesta.fechaFin, 'yyyy-MM-dd');
        await EncuestaService.guardarEncuesta(encuesta);
        await onLoad();
    }else{
        console.log('actualizar', encuesta)
    }
}


const confirmDeleteProduct = (data:any) => {

}
</script>

<template>
    <div class="card">
        <div class="font-semibold text-2xl mb-4">
            Lista de Encuestas
        </div>
        
        <Button label="Crear Nuevo Registro" icon="pi pi-plus" @click="openCreateModal" />

        <DataTable ref="dt" :value="encuestas" dataKey="id" :paginator="true" :rows="10" :filters="filters"
            paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink CurrentPageReport RowsPerPageDropdown"
            :rowsPerPageOptions="[5, 10, 25]"
            currentPageReportTemplate="Showing {first} to {last} of {totalRecords} products">
            <template #header>
                <div class="flex flex-wrap gap-2 items-center justify-between">
                    <IconField>
                        <InputIcon>
                            <i class="pi pi-search" />
                        </InputIcon>
                        <InputText v-model="filters['global'].value" placeholder="Search..." />
                    </IconField>
                </div>
            </template>
            <Column field="id" header="Id" sortable style="min-width: 2rem"></Column>
            <Column field="titulo" header="Titulo" sortable style="min-width: 12rem"></Column>
            <Column field="descripcion" header="Descripcion" sortable style="min-width: 16rem"></Column>
            <Column field="fechaInicio" header="Fecha de Inicio" sortable style="min-width: 8rem">
                <template #body="slotProps">
                    {{ slotProps.data.fechaInicio }}
                </template>
            </Column>
            <Column field="fechaFin" header="Fecha Final" sortable style="min-width: 8rem">
                <template #body="slotProps">
                    {{ slotProps.data.fechaFin }}
                </template>
            </Column>

            <Column :exportable="false" style="min-width: 12rem">
                <template #body="slotProps">
                    <Button icon="pi pi-pencil" outlined rounded class="mr-2" @click="openEditModal(slotProps.data)" />
                    <Button icon="pi pi-trash" outlined rounded severity="danger"
                        @click="confirmDeleteProduct(slotProps.data)" />
                </template>
            </Column>

        </DataTable>
        <EncuestaRegistroModal
        :visible="isModalVisible"
        :mode="modalMode"
        :encuesta="selectEncuesta!"
        @update:visible="isModalVisible = $event"
        @save="handleSave"
        />
    </div>
</template>
