<template>
    <Dialog :visible="visible" :modal="true" :header="modoTitulo" @update:visible="emits('update:visible', $event)"
        :style="{ width: '500px' }" :closable="false" :dismissableMask="false" :closeOnEscape="false">
        <div class="flex">
            <form @submit="enviarDatosFormulario" class="flex flex-col gap-4 w-full">
                <div class="flex flex-col gap-1">
                    <label for="pedido" class="block font-bold mb-3">Pedido</label>
                    <InputText v-model="pedido" v-bind="pedidoAttr" type="text" readonly />
                </div>
                <div class="flex flex-col gap-1">
                    <label for="total_a_facturar" class="block font-bold mb-3">Total pedido</label>
                    <InputNumber v-model.number="total_a_facturar" v-bind="total_a_facturarAttr" type="text" readonly />
                </div>
                <div class="flex flex-col gap-1">
                    <label for="condicion_pago" class="block font-bold mb-3">Condicion de Pago</label>
                    <InputText v-model="condicion_pago" v-bind="condicion_pagoAttr" type="text" readonly />
                </div>
                <!--<div class="flex flex-col gap-1">
                    <label for="estatus" class="block font-bold mb-3">Estatus</label>
                    <Select :options="estatuses" optionLabel="nombre" optionValue="estatus" v-model="estatus"
                        v-bind="estatusAttr" placeholder="Selecciona un Estatus" />
                </div>-->
                <div class="flex flex-col gap-1">
                    <label for="condicion_pago" class="block font-bold mb-3">Rubro</label>
                    <InputText v-model="rubro" v-bind="rubroAttr" type="text" readonly />
                </div>
                <div v-if="props.Pedido?.forma_pago === '01' "> <!--|| props.Pedido?.forma_pago === '03'-->
                    <div class="flex flex-col gap-1">
                        <label for="idfp" class="block font-bold mb-3">Forma de pago</label>
                        <Select :options="usoformapago" optionLabel="nombre" optionValue="idfp"
                            placeholder="Selecciona forma de pago" @change="selectSetFormaDePago($event)" />
                        <!-- <Message severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message> -->
                    </div>
                </div>


                <div class="flex flex-col gap-1" v-if="opcionFormaPago === '1'">
                    <label for="efectivoPedido" class="block font-bold mb-3">Efectivo</label>
                    <InputText type="number" step="true" placeholder="0.00" @blur="MontoEfectivoIngresado($event)" />
                </div>
                <Button v-if="opcionFormaPago === '1'" label="Monto" severity="info" icon="pi pi-plus" class="mt-2"
                    @click="AddMonto(total_efectivo, 'efectivo', 'Efectivo')" />



                <DataTable :value="storePedido.NotaCreditoDisponibles" tableStyle="min-width: 15rem"
                    v-if="opcionFormaPago === '2'">
                    <Column field="documento" header="Documento"></Column>
                    <Column field="aplicacion" header="Bono"></Column>
                    <Column field="monto" header="Monto" style="min-width: 10rem">
                        <template #body="slotProps">
                            $ {{ formatMoney(slotProps.data.monto) }}
                        </template>
                    </Column>
                    <Column :exportable="false" style="min-width: 12rem">
                        <template #body="slotProps">
                            <Button icon="pi pi-plus" outlined rounded class="mr-2"
                                @click="AddMonto(slotProps.data.monto, 'nc', slotProps.data)" />
                        </template>
                    </Column>
                </DataTable>


                <DataTable :value="storePedido.DepositosDisponibles" tableStyle="min-width: 15rem"
                    v-if="opcionFormaPago === '3'">
                    <Column field="documento" header="Documento"></Column>
                    <Column field="aplicacion" header="Bono"></Column>
                    <Column field="monto" header="Monto" style="min-width: 10rem">
                        <template #body="slotProps">
                            $ {{ formatMoney(slotProps.data.monto) }}
                        </template>
                    </Column>
                    <Column :exportable="false" style="min-width: 12rem">
                        <template #body="slotProps">
                            <Button icon="pi pi-plus" outlined rounded class="mr-2"
                                @click="AddMonto(slotProps.data.monto, 'dep', slotProps.data)" />
                        </template>
                    </Column>
                </DataTable>

                <DataTable :value="storePedido.BonosDisponibles" tableStyle="min-width: 15rem"
                    v-if="opcionFormaPago === '4'">
                    <Column field="descPlan" header="Bono"></Column>
                    <Column field="monto" header="Monto" style="min-width: 10rem">
                        <template #body="slotProps">
                            $ {{ formatMoney(slotProps.data.monto) }}
                        </template>
                    </Column>
                    <Column :exportable="false" style="min-width: 12rem">
                        <template #body="slotProps">
                            <Button icon="pi pi-plus" outlined rounded class="mr-2"
                                @click="AddMonto(slotProps.data.monto, 'bono', slotProps.data)" />
                        </template>
                    </Column>
                </DataTable>


                <div v-if="props.Pedido?.formasPagoL">
                    <h5>--- Pagos ---</h5>
                    <DataTable :value="ListMetodoPago" tableStyle="min-width: 25rem">
                        <Column field="descPlan" header="Tipo pago"></Column>
                        <Column field="monto" header="Monto" style="min-width: 10rem">
                            <template #body="slotProps">
                                $ {{ formatMoney(slotProps.data.monto) }}
                            </template>
                        </Column>
                        <Column :exportable="false" style="min-width: 9rem">
                            <template #body="slotProps">
                                <span v-if="slotProps.data.es_bono !='S' || (slotProps.data.es_bono =='S' && slotProps.data.nc_comision==null && props.perfil=='1') "> 
                                    <Button icon="pi pi-times" outlined rounded severity="danger" class="mr-2"
                                    @click="RemoveMonto(slotProps.index, slotProps.data)" />
                                 </span> 
                            </template>
                        </Column>
                    </DataTable>
                    <div class="font-bold">Faltante: ${{ faltantePagos.toFixed(2) }}</div>
                    <div class="font-bold">Ingresado: ${{ total_Ingresado.toFixed(2) }}</div>
                </div>
                <div class="grid grid-cols-2 gap-3">
                    <Button label="Cancelar" icon="pi pi-times" class="p-button-text" @click="closeModal" />
                    <Button type="submit" :label="submitBtnLable" :disabled="DesactivaBtnSave" />
                </div>

            </form>
        </div>
    </Dialog>
</template>

<script setup lang="ts">
import { computed, ref, watchEffect } from 'vue';
import type { FormSubmitEvent } from '@primevue/forms';
import { type Chofer } from '@/types';
import { formatMoney } from '@/utils/formatNumbers';
import { useToast } from 'primevue/usetoast';

import { toTypedSchema } from '@vee-validate/yup';
import { useForm } from "vee-validate";
import { pedidoFormSchema, type MetodoPago, type PedidoFullReporte } from '@/types/pedidos';
import { useGestorPedidos } from '@/store/gestorPedidos';


interface PedidoUpdateFPModalProps {
    visible: boolean;
    mode: 'create' | 'edit',
    Pedido: PedidoFullReporte | null, //Pedido: Pedido | null,
    choferes: Chofer[],
    perfil:string
}

const toast = useToast();
const storePedido = useGestorPedidos();

const props = defineProps<PedidoUpdateFPModalProps>();
const emits = defineEmits(['update:visible', 'save']);
const schemaForm = toTypedSchema(pedidoFormSchema);
const opcionFormaPago = ref('');
const ListMetodoPago = ref<any[]>([]);
const ListMetodoPagoTemp = ref<any[]>([]);
const metodosPagosList = ref<MetodoPago[]>([]);
const total_efectivo = ref(0);
const total_Ingresado = ref(0);
const faltantePagos = ref(0);
const ShowFormasPagoVarias = ref(false);
const DesactivaBtnSave = ref(true);
const usuarioLS = ref(JSON.parse(localStorage.getItem("usuario")!));
const usoformapago = ref([
    { idfp: "1", nombre: "Efectivo" },
    { idfp: "2", nombre: "Nota credito" },
    { idfp: "3", nombre: "Deposito" },
    { idfp: "4", nombre: "Bono" }
]);
const estatuses = [
    { estatus: "0", nombre: "Entrega a domicilio" },
    { estatus: "4", nombre: "Se entrega en CNF" }
];

const modoTitulo = computed(() => {
    return props.mode === 'create' ? 'Cambia forma de pago del pedido' : 'Cambia forma de pago del pedido';
})

const submitBtnLable = computed(() => props.mode === 'create' ? 'Guardar' : 'Actualizar');

const { defineField, handleSubmit, errors, setFieldValue, resetForm } = useForm({
    validationSchema: schemaForm
});

const [pedido, pedidoAttr] = defineField("pedido");
const [total_a_facturar, total_a_facturarAttr] = defineField("total_a_facturar");
const [condicion_pago, condicion_pagoAttr] = defineField("condicion_pago");
//const [estatus, estatusAttr] = defineField("estatus");
const [rubro, rubroAttr] = defineField("rubro");


watchEffect(() => {
    console.log(props.perfil);
    console.log(props.Pedido);
    if (props.Pedido) {
        setFieldValue("pedido", props.Pedido?.pedido);
        setFieldValue("total_a_facturar", props.Pedido?.total_a_facturar);
        setFieldValue("condicion_pago", props.Pedido?.condicion_pago);
        //setFieldValue("estatus", props.Pedido?.estatus);
        setFieldValue("rubro", props.Pedido?.rubro);

        ListMetodoPago.value = props.Pedido?.formasPagoL!;
        ListMetodoPagoTemp.value = props.Pedido?.formasPagoL!;
        total_Ingresado.value = props.Pedido?.totalFormasPago!;
        
    }
})

const enviarDatosFormulario = handleSubmit(async (values) => {
    
    closeModal()
    emits('save', metodosPagosList.value);
});


const closeModal = () => {
    emits('update:visible', false);
    ListMetodoPago.value = ListMetodoPagoTemp.value;
    total_Ingresado.value = props.Pedido?.totalFormasPago!;
    faltantePagos.value = 0;
    opcionFormaPago.value='';

}

const selectSetFormaDePago = (data: any) => {
    opcionFormaPago.value = data.value
}


const onSubmit = ({ valid, values }: FormSubmitEvent) => {
    console.log("aki");
    if (valid) {
        //console.log(values);

        const data = { ...values, ListMetodoPago: ListMetodoPago.value, usuario: usuarioLS.value.usuario,estatus:0 } //, fecha_entrega: formatDate(values.fecha_entrega)
        //console.log(data);
        emits('save', data);
        closeModal();
    }
}

/*  const closeModal = () => {
    emits('update:visible', false);
    ListMetodoPago.value=ListMetodoPagoTemp.value; 
   
    total_Ingresado.value=0;
    DesactivaBtnSave.value=true;
    ShowFormasPagoVarias.value=true;
} */
 

const MontoEfectivoIngresado = (data: any) => {
    const totalFacturar = props.Pedido?.total_a_facturar!
    const recibido = parseFloat(data.srcElement.value);
    total_efectivo.value = recibido
    if (recibido === totalFacturar) {
        ShowFormasPagoVarias.value = false;
    } else {
        ShowFormasPagoVarias.value = true;
    }
}

const AddMonto = (montoIngresado: number, tipo: string, data: string | any) => {
    console.log(data)
    console.log(tipo)
    if (!montoIngresado) {
        toast.add({
            severity: 'danger',
            summary: 'Error',
            detail: 'El monto ingresado no puede ser vacio o cero',
            life: 3000,
            styleClass: "msjError"
        });
        return;
    }

    const totalFacturar = props.Pedido?.total_a_facturar!
    
    // CAMBIOS APLICADOS EL 03-03-2026 INICIO
    if (faltantePagos.value > 0 && tipo === 'bono' ){
        console.log("pasa aki")
        const todosBono=ListMetodoPago.value.every(p => p.tipo != 'efectivo');
        console.log(todosBono)
        // si todos son bonos y se excedio el monto del pago habilitamos el boton para guardar 
        if ( todosBono){ //ListMetodoPago.value.length>0 &&
            console.log("ingrese un monto");
            if (total_Ingresado.value < totalFacturar){
                console.log("permite monto");
                total_Ingresado.value = (total_Ingresado.value + montoIngresado);
                //DesactivaBtnSave.value = false;
                //faltantePagos.value = 0;
                ListMetodoPago.value.push({
                id_folio_forma_pago: data.id.toString(),
                id_forma_pago: null,
                descPlan: data.descPlan,
                monto: data.monto,
                tipo: 'bono'
                });


                const datanew = storePedido.BonosDisponibles.filter(x => x.id != data.id);
                storePedido.BonosDisponibles = datanew;

                metodosPagosList.value = setListadoFormasPago(ListMetodoPago.value)

                //ShowFormasPagoVarias.value = true;
                //DesactivaBtnSave.value = true;
                faltantePagos.value = (totalFacturar - total_Ingresado.value);
                if(total_Ingresado.value === totalFacturar){
                    //faltantePagos.value = 0;
                    ShowFormasPagoVarias.value = false;
                    DesactivaBtnSave.value=false;
                }else{
                    ShowFormasPagoVarias.value = true;
                    DesactivaBtnSave.value = true;
                }

            }
             if (total_Ingresado.value > totalFacturar){
                ShowFormasPagoVarias.value = false;
                DesactivaBtnSave.value = false;
             }

        }else{
             toast.add({ severity: 'danger', summary: 'Error', detail: 'por favor elimina los montos en efectivo primero ingresa bonos', life: 3000, styleClass: "msjError" });
        }
    }else{
    // CAMBIOS APLICADOS EL 03-03-2026 FIN
        console.log(total_Ingresado.value);
        console.log(totalFacturar);
        total_Ingresado.value = (total_Ingresado.value + montoIngresado);

    if (total_Ingresado.value > totalFacturar) {
        console.log("pasa aki else");
        ShowFormasPagoVarias.value = true;
        toast.add({ severity: 'danger', summary: 'Error', detail: 'el monto recibido no puede ser mayor que el total', life: 3000, styleClass: "msjError" });
        total_Ingresado.value = (total_Ingresado.value - montoIngresado);
        return;
    } else if (total_Ingresado.value === totalFacturar) {
        console.log("otro aki else");
        DesactivaBtnSave.value = false;
        faltantePagos.value = 0;
    } else {
        console.log("otro mas aki else");
        ShowFormasPagoVarias.value = true;
        DesactivaBtnSave.value = true;
        faltantePagos.value = (totalFacturar - total_Ingresado.value);
    }

    if (tipo === 'efectivo') {
        ListMetodoPago.value.push({
            id_folio_forma_pago: "0",
            id_forma_pago: null,
            descPlan: '',
            monto: montoIngresado,
            tipo: 'efectivo'
        });
        metodosPagosList.value = setListadoFormasPago(ListMetodoPago.value)
    } else if (tipo === 'bono') {
        ListMetodoPago.value.push({
            id_folio_forma_pago: data.id.toString(),
            id_forma_pago: null,
            descPlan:data.descPlan,
            monto: data.monto,
            tipo: 'bono'
        });


        const datanew = storePedido.BonosDisponibles.filter(x => x.id != data.id);
        storePedido.BonosDisponibles = datanew;

        metodosPagosList.value = setListadoFormasPago(ListMetodoPago.value)
    } else if (tipo === 'nc') {
        ListMetodoPago.value.push({
            id_folio_forma_pago: data.documento.toString(),
            id_forma_pago: null,
            descPlan:data.aplicacion,
            monto: data.monto,
            tipo: 'nc'
        });

        const datanew = storePedido.NotaCreditoDisponibles.filter(x => x.documento != data.documento);
        storePedido.NotaCreditoDisponibles = datanew;

         metodosPagosList.value = setListadoFormasPago(ListMetodoPago.value)
    } else if (tipo === 'dep') {
        ListMetodoPago.value.push({
            id_folio_forma_pago: data.documento.toString(),
            id_forma_pago: null,
            descPlan: data.aplicacion,
            monto: data.monto,
            tipo: 'dep'
        });

        const datanew = storePedido.DepositosDisponibles.filter(x => x.documento != data.documento);
        storePedido.DepositosDisponibles = datanew;

        metodosPagosList.value = setListadoFormasPago(ListMetodoPago.value)
    }
    } //CAMBIOS APLICADOS EL 03-03-2026 se cierra else FIN
}


const RemoveMonto = (indice: number, bono: any) => {
    console.log(bono)
    const totalFacturar = props.Pedido?.total_a_facturar!
    ListMetodoPago.value = ListMetodoPago.value.filter((val, index) => index !== indice);
    total_Ingresado.value = (total_Ingresado.value - bono.monto);
    DesactivaBtnSave.value = total_Ingresado.value === totalFacturar ? false : true;

    

    if (bono.tipo == 'bono') {
        storePedido.BonosDisponibles.push({ id: bono.id_folio_forma_pago, descPlan: bono.descPlan, monto: bono.monto });
    }
    if (bono.tipo == 'nc') {
        storePedido.NotaCreditoDisponibles.push({ documento: bono.id_folio_forma_pago, aplicacion: bono.documento, monto: bono.monto });
    }
    faltantePagos.value = (totalFacturar - total_Ingresado.value);
}

const setListadoFormasPago = (lista: any[]) => {
    const nuevosPagosTransformados = lista.map(mp => ({
        id_forma_pago: mp.id_forma_pago,
        id_folio_forma_pago: mp.id_folio_forma_pago,
        id_programacion: props.Pedido?.id_programacion,
        clave: mp.descPlan,
        monto: mp.monto,
        tipo: mp.tipo,
        usuario_solicita: usuarioLS.value.usuario
    }));
    return nuevosPagosTransformados
}
</script>
<style>
.msjError {
    z-index: 200 !important;
}
</style>