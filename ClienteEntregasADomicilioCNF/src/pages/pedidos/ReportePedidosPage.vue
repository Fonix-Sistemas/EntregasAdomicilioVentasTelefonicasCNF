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
const Choferes = ref<Chofer[]>([]);
const filters = ref({
    'global': { value: null, matchMode: FilterMatchMode.CONTAINS }
});


const chofer=ref('');
const fecha=ref('');

const TotalBono=ref(0);
const TotalEfectivo=ref(0);
const TotalNC=ref(0);
const seleccionados =ref<any[]>([]);
const imprimiendo = ref(false);

    const imprimir = () => {
      if (seleccionados.value.length === 0) {
        alert("Selecciona al menos un registro");
        return;
      }
      window.print();
    };

onMounted(async () => {
    await onLoad();
});

const onLoad = async () => {
    await PedidoService.obtenerReportePedidos(chofer.value,fecha.value).then(res => {
        Pedidos.value = res.filter(datos=>datos.estatus== "1");
        //console.log( Pedidos.value);
    });

    await PedidoService.obtenerListChofer().then(res => {
        Choferes.value = res;
        //console.log(Choferes.value);
    });
}

const totalSeleccionado = computed(() => {
    let total=0;
    
    if (seleccionados.value.length>0) {
        //total +=seleccionados.value.total_a_facturar
        console.log(seleccionados.value);
        seleccionados.value.forEach(registro => {
        //console.log(registro);
        // Segundo nivel: Verificamos si existe la lista de pagos y la recorremos
        if (registro.formasPagoL && Array.isArray(registro.formasPagoL)) {
            registro.formasPagoL.forEach((pago: any) =>{
            // Convertimos a número para evitar errores (limpiando comas si es necesario)
            if(pago.tipo=='efectivo'){
                const monto = parseFloat(String(pago.monto).replace(/,/g, '')) || 0;
            total += monto;
            }
            
            });
        } 
        
        });

    }
    return total;
})

const onSubmit = async ({  values}: FormSubmitEvent) => {  
    console.log(values);    
    if(formatDate(values.fecha)=='1969-12-31' || values.fecha==''){
        fecha.value='';
    }else{
        fecha.value=formatDate(values.fecha);
    }
    if(values.chofer==null ||values.chofer=='null' || values.chofer==''){
        chofer.value='';
    }else{
        chofer.value=values.chofer;
    }
    await PedidoService.obtenerReportePedidos(chofer.value,fecha.value).then(res => {
        Pedidos.value = res.filter(datos=>datos.estatus== "1");
        //console.log( Pedidos.value);
    });
}

const calculateCustomerTotal = computed(() => {
    let total = 0;
    for (let pedido of Pedidos.value) {
        total=(total+pedido.total_a_facturar);
    }
    return total;
})


/*const sumaPorGrupo = computed(() => {
  return Pedidos.value.reduce((acumulado:any, item) => {
    if (!acumulado[item.descripcionfp]) {
      acumulado[item.descripcionfp] = 0;
    }
    acumulado[item.descripcionfp] += parseFloat(item.total_a_facturar);
    return acumulado;
  }, {});
});*/    



</script>
<style>
@media print {
        /* 1. Ocultar botones y elementos de navegación */
        .no-print {
            display: none !important;
        }
        /* ocultamos barra de menu*/
        .layout-sidebar { 
            display: none !important;
        }
        /* ocultamos barra superior menu */
        .layout-topbar { 
            display: none !important;
        }
        /*ocultamos el pie de pagina al imprimir */
        .layout-footer{
             display: none !important;
        }
        /*quitamos margenes al imprimir*/
        .layout-main-container {
            margin-left: 0 !important;
            padding: 0 !important;
            top: 0 !important;
        }
        /*definimos el tamaño de letra al mostrar documento para imprimir*/
        .p-datatable-tbody > tr > td{
            font-size: 8px!important; 
            border-color: 5px 10px!important;
        }
        /* Forzamos al elemento thead a solo mostrar 1 encabezado al imprimir*/
        thead {
            display: table-row-group !important;
        }

        /* se agrego estilo para que no aplique encabezado en cada pagina solo en la principal */
        tr {
            page-break-inside: avoid !important;
        }
        .p-paginator {
            display: none !important;
        }
        /* 2. Ocultar todas las filas del DataTable por defecto */
        tbody tr {
            display: none;
        }

  /* 3. Solo mostrar las filas que tienen el checkbox marcado */
  /*tbody tr.p-highlight, 
  tbody tr.is-selected,
  tbody tr[data-p-selected="true"],
  tbody tr[aria-selected="true"] */
  
.p-datatable-tbody > tr[data-pc-section="rowgroupfooter"],
.p-datatable-tbody > tr[data-p-selected="true"],
.main-table > tbody > tr[data-p-selected="true"]{
    display: table-row !important;
  }
    
  tr[data-p-selected="true"] td * {
    display: inherit; 
    border-color: #ffffff!important;
  }

  /* 4. Forzar que la tabla ocupe todo el ancho */
  .p-datatable {
    width: 100% !important;
  }
  .fila-pago {
        display: block !important;
        clear: both !important;
        width: 100% !important;
    }
}
</style>
<template>
    <div class="card">
        <div class="font-semibold text-2xl mb-4">
            Reporte pedidos entregados
        </div>
        <div class="flex no-print">
            <Form class="flex flex-col gap-4" @submit="onSubmit" >
                <div class="flex flex-wrap items-start gap-4">

                    <FormField v-slot="$field" name="chofer" class="flex flex-col-1 gap-1">
                        <label for="chofer" class="block font-bold mt-3">Chofer</label>
                        <Select :options="Choferes" optionLabel="nombre" optionValue="empleado" 
                        placeholder="Selecciona un chofer" />
                        <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                    </FormField>

                    <FormField v-slot="$field" name="fecha" class="flex flex-col-2 gap-1" >
                        <label for="fecha" class="block font-bold mt-3">Fecha</label>
                        <DatePicker dateFormat="yy-mm-dd" />
                        <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                    </FormField>
                    
                    <div class="grid grid-cols-3 gap-3">
                        <Button type="submit" label="Buscar"/>
                    </div>
                </div>
            </Form>
        </div>

        <div  class="flex mt-4 mb-4">
            <div class="grid grid-cols-3 gap-3">
                <Button type="button" @click="imprimir" class="no-print" label="Imprimir Reporte"/>
            </div>
        </div>

        <DataTable ref="dt" :value="Pedidos" dataKey="pedido" :paginator="true" :rows="10" 
            paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink CurrentPageReport RowsPerPageDropdown"
            :rowsPerPageOptions="[5, 10, 25]"
            currentPageReportTemplate="Vista {first} al {last} de {totalRecords} Pedidos"
             rowGroupMode="subheader" sortMode="single"
             v-model:selection="seleccionados"
             :class="{ 'solo-imprimir-seleccion': imprimiendo }"
             >
             <!-- Columna de Checkbox (la ocultamos en la impresión) -->
            <Column selectionMode="multiple" headerStyle="width: 3rem" class="no-print"></Column>
            <Column field="pedido" header="Pedido" sortable style="min-width: 2rem" bodyStyle="text-align: center"></Column>
            <Column field="fecha_pedido" header="Fecha pedido" sortable style="min-width: 2rem" bodyStyle="text-align: center">
                <template #body="slotProps">
                    {{ formatDate(slotProps.data.fecha_pedido) }}
                </template>
            </Column>
            <Column field="daf" header="DAF" sortable style="min-width: 2rem" bodyStyle="text-align: center"></Column>
            <Column field="nombre" header="Nombre" sortable style="min-width: 2rem"></Column>
            <Column field="total_unidades" header="Total unidades" sortable style="min-width: 2rem" bodyStyle="text-align: center">
                <template #body="slotProps">
                    {{ formatNumber(slotProps.data.total_unidades) }}
                </template>
            </Column>
            
            <Column field="forma_pago" header="Forma de pago" sortable style="min-width: 8rem">
                <template #body="slotProps">
                    <div class="text-end fila-pago" v-if="slotProps.data.formasPagoL && slotProps.data.formasPagoL.length > 0">
                        
                        <div v-for="(forma, index) in slotProps.data.formasPagoL" :key="index" class="mb-1">
                            
                            {{ forma.tipo.charAt(0).toUpperCase() + forma.tipo.slice(1) }} 
                            
                            
                            - ${{ formatMoney(forma.monto) }}
                            
                        </div>

                    </div>
                </template>
            </Column>

            <Column field="total_a_facturar" header="Total a facturar" sortable style="min-width: 2rem" bodyStyle="text-align: right">
                 <template #body="slotProps">
                    ${{ formatMoney(slotProps.data.total_a_facturar) }}
                </template>
            </Column>
                 <template #groupfooter="slotProps" >
                <div class="flex justify-end font-bold w-full">Total efectivo: ${{ formatMoney(totalSeleccionado.toString()) }}</div>
            </template> 
        </DataTable>
    </div>
</template>
