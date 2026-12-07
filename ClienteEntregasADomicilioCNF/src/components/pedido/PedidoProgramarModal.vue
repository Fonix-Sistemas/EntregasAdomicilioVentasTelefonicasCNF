<template>
    <Dialog :visible="visible" :modal="true" :header="modoTitulo" @update:visible="emits('update:visible', $event)"
        :style="{ width: '500px' }">
        <div class="flex">
            <Form :initialValues :resolver="validationsResolver" @submit="onSubmit" class="flex flex-col gap-4 w-full">
                <FormField v-slot="$field" name="pedido" class="flex flex-col gap-1">
                    <label for="pedido" class="block font-bold mb-3">Pedido</label>
                    <InputText type="text" readonly />
                </FormField>

                <FormField v-slot="$field" name="forma_pago" class="flex flex-col gap-1" hidden>
                    <label for="forma_pago" class="block font-bold mb-3">Forma pago</label>
                    <InputText type="text" readonly />
                </FormField>
                <label for="formapago" class="block font-bold mb-3">Forma pago</label>
                <DataTable :value="FormasPago" tableStyle="min-width: 25rem">
                        <Column field="tipo" ></Column>
                        <Column field="monto"  style="min-width: 10rem">
                            <template #body="slotProps">
                                $ {{ formatMoney(slotProps.data.monto) }}
                            </template>
                        </Column>
                        
                </DataTable>
                <FormField v-slot="$field" name="rubro" class="flex flex-col gap-1">
                    <label for="rubro" class="block font-bold mb-3">Lugar entrega pedido</label>
                    <InputText type="text" readonly />
                </FormField>

                <FormField v-slot="$field" name="chofer" class="flex flex-col gap-1">
                    <label for="chofer" class="block font-bold mb-3">Lista de choferes</label>
                    <Select :options="props.choferes" optionLabel="nombre" optionValue="empleado" 
                    placeholder="Selecciona un chofer" />
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>

                 <FormField v-slot="$field" name="estatus" class="flex flex-col gap-1">
                    <label for="estatus" class="block font-bold mb-3">Estatus</label>
                    <Select :options="estatuses" optionLabel="nombre" optionValue="estatus" 
                    placeholder="Selecciona un Estatus" @change="EligeEstatusPedido($event)"/>
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>

                <FormField v-slot="$field" name="fecha_entrega" class="flex flex-col gap-1" v-if="ShowFechaEntrega">
                    <label for="fecha_entrega" class="block font-bold mb-3">Fecha de Entrega</label>
                    <DatePicker dateFormat="yy-mm-dd" />
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>
                <!-- <h5>Metodo de pago</h5>
                <FormField v-slot="$field" name="efectivo" class="flex flex-col gap-1">
                    <label for="efectivo" class="block font-bold mb-3">Efectivo</label>
                    <InputText type="text" placeholder="0.00" @blur="MontoEfectivoIngresado($event)"/>
                </FormField>
                <div v-if="ShowFormasPagoVarias" class="flex flex-wrap gap-4">
                    <FormField v-slot="$field" name="nota_credito" class="flex items-center gap-2" >
                        <div class="flex items-center gap-2">
                            <Checkbox name="nota_credito"  binary />
                            <label for="nota_credito"> Nota credito </label>
                        </div>
                    </FormField>
                     <FormField v-slot="$field" name="deposito" class="flex flex-wrap gap-1">
                        <div class="flex items-center gap-2">
                            <Checkbox inputId="deposito" binary/>
                            <label for="cheese"> Deposito </label>
                        </div>
                    </FormField>
                    <FormField v-slot="$field" name="bono" class="flex flex-wrap gap-1">
                        <div class="flex items-center gap-2">
                            <Checkbox inputId="bono" binary />
                            <label for="cheese"> Bono </label>
                        </div>
                    </FormField>
                </div>   -->
                <FormField v-slot="$field" name="total_a_facturar" class="flex flex-col gap-1">
                    <InputText type="text" readonly="true" hidden/>
                </FormField>
                <div class="grid grid-cols-2 gap-3">
                    <Button label="Cancelar" icon="pi pi-times" class="p-button-text" @click="closeModal" />
                    <Button type="submit" :label="submitBtnLable" :disabled="DesactivaBtnSave"/>
                </div>

            </Form>
        </div>
    </Dialog>
</template>

<script setup lang="ts">
import { computed, reactive, watch, ref,onMounted } from 'vue';
import type { FormSubmitEvent } from '@primevue/forms';
import { valibotResolver } from '@primevue/forms/resolvers/valibot';
import { type PedidoForm, type Pedido, type Chofer, pedidoRequestSchema,type FormaPagoPedido } from '@/types';
import { formatDate } from '@/utils/formatDate';
import { formatMoney } from '@/utils/formatNumbers';
import { any, date, nullable } from 'valibot';
import { isExists } from 'date-fns';
import { useToast } from 'primevue/usetoast';
import { PedidoService } from '@/services/PedidoService';

const toast = useToast();

const FormasPago = ref<FormaPagoPedido[]>([]);

interface PedidoProgramarModalProps {
    visible: boolean;
    mode: 'create' | 'edit',
    Pedido: Pedido | null,
    choferes: Chofer[]
}

const totalFactura=ref('');
const ShowFormasPagoVarias=ref(true);
const ShowFechaEntrega=ref(true);
const DesactivaBtnSave=ref(true);
const props = defineProps<PedidoProgramarModalProps>();
const emits = defineEmits(['update:visible', 'save']);
const estatuses = [
    { estatus:"0", nombre:"Seleccione..." },
    { estatus:"1", nombre:"Entregado" },
    { estatus:"2", nombre:"Programado" },
    { estatus:"3", nombre:"Cancelado" }
]

let initialValues = reactive<PedidoForm>({
    pedido: '',
    forma_pago: '',
    rubro: '',
    fecha_entrega: new Date(),
    chofer: '',
    estatus: '',
    total_a_facturar:''

});

watch(() => props.Pedido!, async(newPedido, oldPedido) => {
    //console.log(newPedido);
    if(newPedido){
        
        /* if(newPedido.efectivo==='0'){
            newPedido.efectivo='0.0';
        } */
        
        
        initialValues.pedido = newPedido.pedido;
        initialValues.forma_pago= newPedido.forma_pago;
        initialValues.chofer = newPedido.chofer;
        initialValues.estatus = newPedido.estatus;
        initialValues.fecha_entrega = newPedido.fecha_entrega? new Date(newPedido.fecha_entrega!):new Date();//;
        /* initialValues.efectivo=newPedido.efectivo;
         initialValues.nota_credito=newPedido.nota_credito;
        initialValues.deposito=newPedido.deposito;
        initialValues.bono=newPedido.bono; */
        initialValues.total_a_facturar=newPedido.total_a_facturar; 
        initialValues.rubro=newPedido.rubro; 
    }
    if(newPedido.estatus=="1"){
        ShowFechaEntrega.value=false;
        DesactivaBtnSave.value=true;
    }else if(newPedido.estatus=="3"){
        ShowFechaEntrega.value=false;
        DesactivaBtnSave.value=true;
    }else{
        ShowFechaEntrega.value=true;
        DesactivaBtnSave.value=false;

    }

    totalFactura.value=formatMoney(newPedido.total_a_facturar);
    //console.log(totalFactura.value);
    /* if(initialValues.efectivo==newPedido.total_a_facturar){
        ShowFormasPagoVarias.value=false;
    }else{
        ShowFormasPagoVarias.value=true;
    } */

    await PedidoService.obtenerFormasPagoPedido(newPedido.pedido).then(res => {
        FormasPago.value = res;
        //console.log(FormasPago.value);
    });

},{ deep:true })

const validationsResolver = valibotResolver(pedidoRequestSchema);

const modoTitulo = computed(() => {
    return props.mode === 'create' ? 'Programar entrega de pedido' : 'Programar entrega de pedido';
})

const submitBtnLable = computed(() => props.mode === 'create' ? 'Guardar' : 'Programar');

const onSubmit = ({ valid, values, errors}: FormSubmitEvent) => {
  
    console.log("clic",errors);
    if (valid) {
        //console.log(values);
       if(values.estatus=="1" || values.estatus=="3"){
            values.fecha_entrega=new Date(values.fecha_entrega);
        }
        if(values.estatus=="3" && values.chofer==null){
            values.chofer='C0000';
        }
        if(values.estatus=="2" && values.chofer==null){
            toast.add({ severity: 'warn', summary: 'Atención', detail: 'El chofer es requerido', life: 3000 });
            return;
        }
        
        const data = { ...values, fecha_entrega: formatDate(values.fecha_entrega)}
        
        emits('save', data);
        closeModal();
        
    }
}

const closeModal = () => {
    emits('update:visible', false);
}

const EligeEstatusPedido = (data:any) => {
    if(data.value=="1"){
        ShowFechaEntrega.value=false;
    }else if(data.value=="3"){
        ShowFechaEntrega.value=false;
    }else{
        ShowFechaEntrega.value=true;
        DesactivaBtnSave.value=false;
    }
    //console.log("click",data.value)
}
const MontoEfectivoIngresado = (data:any) => {
    const recibido=parseFloat(data.srcElement.value);
    const totalFac=parseFloat(totalFactura.value);
    if(recibido==totalFac){
        //console.log("son igual");
        ShowFormasPagoVarias.value=false;
    }else{
        //console.log("son diferente");
        ShowFormasPagoVarias.value=true;
    }
}
</script>