<script setup lang="ts">
import { onMounted, ref,computed } from 'vue';
import { format } from "date-fns";
import { FilterMatchMode } from '@primevue/core/api';
import type { Pedido, Chofer, PedidoReporte } from '@/types';
import { PedidoService } from '@/services/PedidoService';
import { useToast } from 'primevue/usetoast';
import { formatDate } from '@/utils/formatDate';
import { formatMoney, formatNumber } from '@/utils/formatNumbers';
import type { FormSubmitEvent } from '@primevue/forms';
import { any } from 'valibot';

const toast = useToast();

const Pedidos = ref<PedidoReporte[]>([]);
const filters = ref({
    'global': { value: null, matchMode: FilterMatchMode.CONTAINS }
});

const pedidoB=ref('ME');
const fecha = new Date();
const año = fecha.getFullYear();
const mes = String(fecha.getMonth() + 1).padStart(2, '0');
const dia = String(fecha.getDate()).padStart(2, '0');
const formato = `${año}-${mes}-${dia}`;
const fechaInicio=ref(formato);
const fechaFin=ref(formato);

const TotalBono=ref(0);
const TotalEfectivo=ref(0);
const TotalNC=ref(0);
const usuarioLS=ref(JSON.parse(localStorage.getItem("usuario")!));
onMounted(async () => {
    await onLoad();
});

const onLoad = async () => {
    await PedidoService.obtenerPedidosFormaPago(fechaInicio.value,fechaFin.value,pedidoB.value).then(res => {
        //Pedidos.value = res;
        if(usuarioLS.value.id_perfil===7){
            Pedidos.value = res.filter(datos=>datos.usuario== usuarioLS.value.usuario );
        }else{
            Pedidos.value = res;
        }
        //console.log( Pedidos.value);
    });

}


const onSubmit = async ({  values}: FormSubmitEvent) => {  
    console.log(values);   

    if(formatDate(values.fechaInicio)=='1969-12-31' || (values.fechaFin)=='1969-12-31' || values.fechaInicio=='' || values.fechaFin==''){
         values.fechaInicio='';
         values.fechaFin='';
    }else{
        if(values.pedidoB== null || values.pedidoB== ''){
            pedidoB.value
        }else{
            pedidoB.value=values.pedidoB;
        }
        fechaInicio.value=formatDate(values.fechaInicio);
        fechaFin.value=formatDate(values.fechaFin);
        

    }
    
    await PedidoService.obtenerPedidosFormaPago(fechaInicio.value,fechaFin.value,pedidoB.value).then(res => {
        Pedidos.value = res;
        if(usuarioLS.value.id_perfil===7){
            Pedidos.value = res.filter(datos=>datos.usuario== usuarioLS.value.usuario );
        }else{
            Pedidos.value = res;
        }
    });
}


const calculateCustomerTotal = computed(() => {
    let total = 0;
    for (let pedido of Pedidos.value) {
        total=(total+pedido.total_a_facturar);
    }
    return total;
})

  
const sumaPorGrupo = computed(() => {

    
    return Pedidos.value.reduce((acumulado:any, item) => {
        return item.formasPagoL.reduce((acumulado2:any, pagos)=>{
            if (!acumulado2[pagos.tipo]) {
            acumulado2[pagos.tipo] = 0;
            }
            acumulado2[pagos.tipo] += parseFloat(pagos.monto.toString());
            return acumulado2;
        }, {});
    
  }, {});
  
});
</script>

<template>
    <div class="card">
        <div class="font-semibold text-2xl mb-4">
            Pedidos con formas de pago 
        </div>
        <div class="flex">
            <Form class="flex flex-col gap-4" @submit="onSubmit" >
                <div class="flex flex-wrap items-start gap-4">

                    <FormField v-slot="$field" name="fechaInicio" class="flex flex-col-2 gap-1" >
                        <label for="fechaInicio" class="block font-bold mt-3">Desde</label>
                        <DatePicker dateFormat="yy-mm-dd" />
                        <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                    </FormField>
                    <FormField v-slot="$field" name="fechaFin" class="flex flex-col-2 gap-1" >
                        <label for="fechaFin" class="block font-bold mt-3">Hasta </label>
                        <DatePicker dateFormat="yy-mm-dd" />
                        <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                    </FormField>
                    <FormField v-slot="$field" name="pedidoB" class="flex flex-col-2 gap-1" >
                        <label for="pedidoB" class="block font-bold mt-3">Pedido</label>
                        <InputText  placeholder="Numero ME3-00000..." />
                    </FormField>
                    <div class="grid grid-cols-3 gap-3">
                        <Button type="submit" label="Buscar"/>
                    </div>
                </div>
            </Form>
        </div>
        <DataTable ref="dt" :value="Pedidos" dataKey="pedido" :paginator="true" :rows="10" 
            paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink CurrentPageReport RowsPerPageDropdown"
            :rowsPerPageOptions="[5, 10, 25]"
            currentPageReportTemplate="Vista {first} al {last} de {totalRecords} Pedidos"
             rowGroupMode="subheader" sortMode="single"
             
             >
            
            <Column field="pedido" header="Pedido" sortable style="min-width: 2rem"></Column>
            <Column field="fecha_pedido" header="Fecha pedido" sortable style="min-width: 2rem">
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
            <Column field="estatus" header="Estado" sortable style="min-width: 2rem"></Column>
             <Column field="estado" header="Estado Softland" sortable style="min-width: 2rem"></Column>
             <Column field="forma_pago" header="Forma de pago" sortable style="min-width: 8rem">
                <template #body="slotProps">
                    <DataTable :value="slotProps.data.formasPagoL" tableStyle="min-width: 15rem" v-if="slotProps.data.formasPagoL.length>0">
                        <Column field="id_folio_forma_pago" header="" style="min-width: 10rem" class="flex justify-end">
                             <template #body="slotProps">
                               {{ slotProps.data.tipo.charAt(0).toUpperCase() + slotProps.data.tipo.slice(1)  }} - <span v-if="slotProps.data.id_folio_forma_pago !='0'">{{ slotProps.data.id_folio_forma_pago }} -</span>${{ formatMoney(slotProps.data.monto) }}
                            </template>
                        </Column>
                        
                    </DataTable> 
                </template>
            </Column>
            
            <Column field="total_a_facturar" header="Total a facturar" sortable style="min-width: 2rem">
                 <template #body="slotProps">
                    ${{ formatMoney(slotProps.data.total_a_facturar) }}
                </template>
            </Column>
                <template #groupfooter="slotProps" >
                     <!-- <div class="flex justify-end font-bold w-full" v-for="(total, tipo) in sumaPorGrupo" :key="tipo">
                        {{ tipo }}: ${{ formatMoney(total) }} </br>
                    </div>  -->
                <div class="flex justify-end font-bold w-full">Total general: ${{ formatMoney(calculateCustomerTotal.toString()) }}</div>
            </template>
        </DataTable>
    </div>
</template>
