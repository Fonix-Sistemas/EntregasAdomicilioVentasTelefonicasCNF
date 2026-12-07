<template>
    <Dialog :visible="visible" :modal="true" :header="modoTitulo" @update:visible="emits('update:visible', $event)"
        :style="{ width: '500px' }" :closable="false" :dismissableMask="false" :closeOnEscape="false">
        <div class="flex " >
            <Form :initialValues :resolver="validationsResolver" @submit="onSubmit" class="flex flex-col gap-4 w-full">
                <FormField v-slot="$field" name="pedido" class="flex flex-col gap-1">
                    <label for="pedido" class="block font-bold mb-3">Pedido</label>
                    <InputText type="text" readonly />
                </FormField>
                <FormField v-slot="$field" name="total_a_facturar" class="flex flex-col gap-1">
                    <label for="total_a_facturar" class="block font-bold mb-3">Total pedido</label>
                    <InputText type="text" readonly />
                </FormField> 
                <FormField v-slot="$field" name="forma_pago" class="flex flex-col gap-1">
                    <!-- <label for="forma_pago" class="block font-bold mb-3">Condicion de Pago</label> -->
                    <InputText type="hidden" readonly />
                </FormField>
                <FormField v-slot="$field" name="rubro" class="flex flex-col gap-1">
                    <label for="rubro" class="block font-bold mb-3">Rubro</label>
                    <InputText type="text" readonly />
                </FormField> 
                <!--<FormField v-slot="$field" name="estatus" class="flex flex-col gap-1">
                    <label for="estatus" class="block font-bold mb-3">Estatus</label>
                    <Select :options="estatuses" optionLabel="nombre" optionValue="estatus" 
                    placeholder="Selecciona un Estatus" />
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>-->
                <div  v-if="ShowFormasPagoVarias">
                    <FormField v-slot="$field" name="idfp" class="flex flex-col gap-1">
                        <label for="idfp" class="block font-bold mb-3">Forma de pago</label>
                        <Select :options="usoformapago" optionLabel="nombre" optionValue="idfp" 
                        placeholder="Selecciona forma de pago" @change="EligeFPPedido($event)"/>
                        <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                    </FormField>
                </div>
                    <DataTable :value="NotaCreditoDisponibles" tableStyle="min-width: 15rem" v-if="ShowNotaCredito">
                        <Column field="documento" header="Documento"></Column>
                        <Column field="aplicacion" header="Bono"></Column>
                        <Column field="monto" header="Monto" style="min-width: 10rem">
                             <template #body="slotProps">
                                $ {{ formatMoney(slotProps.data.monto) }}
                            </template>
                        </Column>
                        <Column :exportable="false" style="min-width: 12rem">
                            <template #body="slotProps">
                                <Button icon="pi pi-plus" outlined rounded class="mr-2" @click="AddMonto(slotProps.data.monto,'nc',slotProps.data)" />
                            </template>
                        </Column>
                    </DataTable>
                    <DataTable :value="DepositosDisponibles" tableStyle="min-width: 15rem" v-if="ShowDepositos">
                        <Column field="documento" header="Documento"></Column>
                        <Column field="aplicacion" header="Bono"></Column>
                        <Column field="monto" header="Monto" style="min-width: 10rem">
                             <template #body="slotProps">
                                $ {{ formatMoney(slotProps.data.monto) }}
                            </template>
                        </Column>
                        <Column :exportable="false" style="min-width: 12rem">
                            <template #body="slotProps">
                                <Button icon="pi pi-plus" outlined rounded class="mr-2" @click="AddMonto(slotProps.data.monto,'dep',slotProps.data)" />
                            </template>
                        </Column>
                    </DataTable>

                    <DataTable :value="BonosDisponibles" tableStyle="min-width: 15rem" v-if="ShowBono">
                        <Column field="descPlan" header="Bono"></Column>
                        <Column field="monto" header="Monto" style="min-width: 10rem">
                             <template #body="slotProps">
                                $ {{ formatMoney(slotProps.data.monto) }}
                            </template>
                        </Column>
                        <Column :exportable="false" style="min-width: 12rem">
                            <template #body="slotProps">
                                <Button icon="pi pi-plus" outlined rounded class="mr-2" @click="AddMonto(slotProps.data.monto,'bono',slotProps.data)" />
                            </template>
                        </Column>
                    </DataTable>
                    <FormField v-slot="$field" name="efectivoPedido" class="flex flex-col gap-1" v-if="ShowEfectivo">
                        <label for="efectivoPedido" class="block font-bold mb-3">Efectivo</label>
                        <InputText type="text" v-value="efectivoPedido" placeholder="0.00" @blur="MontoEfectivoIngresado($event)"/>
                    </FormField>
                    <Button v-if="ShowEfectivo" label="Monto" severity="info"  icon="pi pi-plus"  class="mt-2" @click="AddMonto(total_efectivo,'efectivo','Efectivo')" />
                    
               
                
                <div v-if="ListMetodoPago.length>0">
                    <h5>--- Pagos ---</h5>
                    <DataTable :value="ListMetodoPago" tableStyle="min-width: 25rem" >
                        <Column field="descPlan" header="Tipo pago"></Column>
                        <Column field="monto" header="Monto" style="min-width: 10rem">
                             <template #body="slotProps">
                                $ {{ formatMoney(slotProps.data.monto) }}
                            </template>
                        </Column>
                        <Column :exportable="false" style="min-width: 9rem">
                            <template #body="slotProps" >
                                <Button icon="pi pi-times" outlined rounded severity="danger" class="mr-2" @click="RemoveMonto(slotProps.index,slotProps.data)" />
                            </template>
                        </Column>
                    </DataTable>
                    <div class="font-bold">Faltante: ${{faltantePagos.toFixed(2) /*parseFloat(totalFactura)-total_Ingresado*/}}</div>
                    <div class="font-bold">Ingresado: ${{total_Ingresado.toFixed(2)}}</div>
                </div>
                <div class="grid grid-cols-2 gap-3">
                    <Button label="Cancelar" icon="pi pi-times" class="p-button-text" @click="closeModal" />
                    <Button type="submit" :label="submitBtnLable" :disabled="DesactivaBtnSave"/>
                </div>

            </Form>
        </div>
    </Dialog>
</template>

<script setup lang="ts">
import { computed, reactive, watch, ref } from 'vue';
import type { FormSubmitEvent } from '@primevue/forms';
import { valibotResolver } from '@primevue/forms/resolvers/valibot';
import { type FormaPagoPedidoForm, type Pedido, type Chofer, formapagoRequestSchema, type SolicitudesNC, type NotaCreditoDAF, type PedidoReporte } from '@/types';
import { formatDate } from '@/utils/formatDate';
import { formatMoney } from '@/utils/formatNumbers';
import { any, date, nullable, number } from 'valibot';
import { isExists } from 'date-fns';
import { PedidoService } from '@/services/PedidoService';
import { useToast } from 'primevue/usetoast';

const toast = useToast();

interface PedidoFPModalProps {
    visible: boolean;
    mode: 'create' | 'edit',
    Pedido: PedidoReporte | null, //Pedido: Pedido | null,
    choferes: Chofer[]
}
/*interface formaPagoPedido{
    idx:string,
    clave:string,
    monto:number,
    tipo:string
}*/
interface formaPagoPedido{
    id_folio_forma_pago:string,
    monto:number,
    tipo:string
    descPlan:string,
    id_forma_pago:number,
}
const ShowFormaPago=ref(false);
const efectivoPedido=ref('');
const BonosDisponibles = ref<SolicitudesNC[]>([]);
const NotaCreditoDisponibles = ref<NotaCreditoDAF[]>([]);
const DepositosDisponibles = ref<NotaCreditoDAF[]>([]);

const BonosDisponiblesTemp = ref<SolicitudesNC[]>([]);
const NotaCreditoDisponiblesTemp = ref<NotaCreditoDAF[]>([]);
const DepositosDisponiblesTemp = ref<NotaCreditoDAF[]>([]);

const ListMetodoPago= ref<formaPagoPedido[]>([]); 
const total_efectivo=ref(0);
const total_Ingresado=ref(0);
const faltantePagos=ref(0);
const totalFactura=ref(0);
const ShowFormasPagoVarias=ref(false);
const ShowFechaEntrega=ref(true);
const DesactivaBtnSave=ref(true);
const ShowEfectivo=ref(false);
const ShowBono=ref(false);
const ShowNotaCredito=ref(false);
const ShowDepositos=ref(false);
const props = defineProps<PedidoFPModalProps>();
const emits = defineEmits(['update:visible', 'save']);
const usuarioLS=ref(JSON.parse(localStorage.getItem("usuario")!));
const condicionespago = [
    { idcp:"1", nombre:"Contado" },
    { idcp:"2", nombre:"Credito 7 dias" }
]
const usoformapago = [
    { idfp:"1", nombre:"Efectivo" },
    { idfp:"2", nombre:"Nota credito" },
    { idfp:"3", nombre:"Deposito" },
    { idfp:"4", nombre:"Bono" }
]

let initialValues = reactive<FormaPagoPedidoForm>({
    pedido: '',
    forma_pago: '',    
    total_a_facturar:0,
    ListMetodoPago:[],
    usuario:'',
    rubro:''
    //estatus:'0'

});

const estatuses = [
    { estatus:"0", nombre:"Entrega a domicilio" },
    { estatus:"4", nombre:"Se entrega en CNF" }
]




watch(() => props.Pedido!, (newPedido, oldPedido) => {
    //console.log(newPedido);
    if(newPedido){
              
        
        initialValues.pedido = newPedido.pedido;
        initialValues.forma_pago= newPedido.forma_pago;
        initialValues.total_a_facturar=newPedido.total_a_facturar;
        initialValues.ListMetodoPago=[]; //newPedido.formasPagoL;
        initialValues.usuario=usuarioLS.value.usuario;
        initialValues.rubro=newPedido.rubro;
        faltantePagos.value=newPedido.total_a_facturar;
    }
    //ListMetodoPago.value=newPedido.formasPagoL;
    //faltantePagos.value= totalFac-recibido;
    const ingresadoList= ListMetodoPago.value.reduce((acumula, valores) => {
        return acumula + valores.monto;
    },0); 
    //console.log(ingresadoList);

    if(newPedido.forma_pago==="01" || newPedido.forma_pago==="03"){
        ListMetodoPago.value=[]; 
        ShowFormasPagoVarias.value=true;
    }else{
        ListMetodoPago.value=[]; 
        ShowFormasPagoVarias.value=false;
        DesactivaBtnSave.value=false;
    }
    //const cleaned = newPedido.total_a_facturar.replace(/,/g, "");  
    //const num = parseFloat(cleaned);      
    //const resultado=  num.toFixed(2); 
    totalFactura.value=newPedido.total_a_facturar;
    //console.log(totalFactura.value);
    
    PedidoService.obtenerBonosDAF(newPedido.daf).then(res => {
        BonosDisponibles.value = res;
        BonosDisponiblesTemp.value =res;
        //console.log( BonosDisponibles.value);
    });

    PedidoService.obtenerNotaCreditoDAF(newPedido.daf).then(res => {
        NotaCreditoDisponibles.value = res;
        NotaCreditoDisponiblesTemp.value = res;
        //console.log( NotaCreditoDisponibles.value);
    });

    PedidoService.obtenerDepositosDAF(newPedido.daf).then(res => {
        DepositosDisponibles.value = res;
        DepositosDisponiblesTemp.value = res;
        //console.log( NotaCreditoDisponibles.value);
    });

},{ deep:true })

const validationsResolver = valibotResolver(formapagoRequestSchema);

const modoTitulo = computed(() => {
    return props.mode === 'create' ? 'Forma de pago del pedido' : 'Forma de pago del pedido';
})

const submitBtnLable = computed(() => props.mode === 'create' ? 'Guardar' : 'Asignar');

const onSubmit = ({ valid, values}: FormSubmitEvent) => {
    if (valid) {
        //console.log(values);
        
        const data = { ...values,ListMetodoPago:ListMetodoPago.value,usuario:usuarioLS.value.usuario,estatus:'0'} //, fecha_entrega: formatDate(values.fecha_entrega)
        //console.log(data);
        emits('save', data);
        closeModal();
    }
}

const closeModal = () => {
    emits('update:visible', false);
    ListMetodoPago.value=[]; 
    ShowEfectivo.value=false;
    ShowBono.value=false;
    ShowNotaCredito.value=false;
    ShowDepositos.value=false;
    total_Ingresado.value=0;
    DesactivaBtnSave.value=true;
    ShowFormasPagoVarias.value=true;
    BonosDisponibles.value=BonosDisponiblesTemp.value;
    NotaCreditoDisponibles.value=NotaCreditoDisponiblesTemp.value;
    DepositosDisponibles.value =DepositosDisponiblesTemp.value; 


    if(initialValues.forma_pago==="01" || initialValues.forma_pago==="03"){
        ListMetodoPago.value=[]; 
        ShowFormasPagoVarias.value=true;
    }else{
        ListMetodoPago.value=[]; 
        ShowFormasPagoVarias.value=false;
        DesactivaBtnSave.value=false;
    }
}

const EligeFPPedido = (data:any) => {
    if(data.value=="1"){
        //ListMetodoPago.value=[]; 
        ShowEfectivo.value=true;
        ShowBono.value=false;
        ShowNotaCredito.value=false;
        ShowDepositos.value=false;
    }else  if(data.value=="2"){
        ShowEfectivo.value=false;
        ShowBono.value=false;
        ShowNotaCredito.value=true;
        ShowDepositos.value=false;
        //console.log(NotaCreditoDisponibles.value)
    }
    else  if(data.value=="3"){
        ShowEfectivo.value=false;
        ShowBono.value=false;
        ShowNotaCredito.value=false;
        ShowDepositos.value=true;
        //console.log(NotaCreditoDisponibles.value)
    }
    else  if(data.value=="4"){
        ShowEfectivo.value=false;
        ShowBono.value=true;
        ShowNotaCredito.value=false;
        ShowDepositos.value=false;
        //console.log(BonosDisponibles.value)
    }
    //console.log("click",data.value)
}
const MontoEfectivoIngresado = (data:any) => {
    const recibido=parseFloat(data.srcElement.value);
    const totalFac=totalFactura.value;
    //console.log("recibido",data);
    //console.log("factura",totalFac);
    total_efectivo.value=recibido;
    if(recibido==totalFac){
        //console.log("son igual");
        ShowFormasPagoVarias.value=false;
    }else{
        //console.log("son diferente");
        ShowFormasPagoVarias.value=true;
    }
}

const AddMonto = (data:number,tipo:string,descrip:any) => {
    //console.log(faltantePagos.value);
    console.log(tipo);
    if (!data) {
        toast.add({
            severity: 'danger',
            summary: 'Error',
            detail: 'El monto ingresado no puede ser vacio y/o cero',
            life: 3000,
            styleClass: "msjError"
        });
        return;
    }

    const totalFac=totalFactura.value;//parseFloat(result);

    // CAMBIOS APLICADOS EL 03-03-2026 INICIO
    if (faltantePagos.value > 0 && tipo === 'bono' ){
        //console.log("pasa aki")
        const todosBono=ListMetodoPago.value.every(p => p.tipo != 'efectivo');
        console.log(todosBono)
        // si todos son bonos y se excedio el monto del pago habilitamos el boton para guardar 
        if ( todosBono){ //ListMetodoPago.value.length>0 &&
            console.log("ingrese un monto");
            if (total_Ingresado.value < totalFac){
                console.log("permite monto");
                total_Ingresado.value = (total_Ingresado.value + data);
                //DesactivaBtnSave.value = false;
                //faltantePagos.value = 0;
                ListMetodoPago.value.push({id_folio_forma_pago:descrip.id.toString(),descPlan:descrip.descPlan,monto:data,tipo:'bono',id_forma_pago:0});
                const datanew=BonosDisponibles.value.filter(x=>x.id !=descrip.id ); 
                BonosDisponibles.value=datanew;


                
                //total_Ingresado.value=(total_Ingresado.value+data);
    
                const recibido=Number( total_Ingresado.value.toFixed(2));
    
                faltantePagos.value= (totalFac-recibido);
                if(recibido===totalFac){
                    //faltantePagos.value = 0;
                    ShowFormasPagoVarias.value = false;
                    DesactivaBtnSave.value=false;
                }else{
                    ShowFormasPagoVarias.value = true;
                    DesactivaBtnSave.value = true;
                }

            }
             if (total_Ingresado.value > totalFac){
                ShowFormasPagoVarias.value = false;
                DesactivaBtnSave.value = false;
             }

        }else{
             toast.add({ severity: 'danger', summary: 'Error', detail: 'por favor elimina los montos en efectivo primero ingresa bonos', life: 3000, styleClass: "msjError" });
        }
    }else{
    // CAMBIOS APLICADOS EL 03-03-2026 FIN
    total_Ingresado.value=(total_Ingresado.value+data);
    
    const recibido=Number( total_Ingresado.value.toFixed(2));
    
      

    if(recibido>totalFac){
        ShowFormasPagoVarias.value=true;
        //console.log("el monto recibido no puede ser mayor que el total");
        toast.add({ severity: 'danger', summary: 'Error', detail: 'el monto recibido no puede ser mayor que el total', life: 3000,styleClass: "msjError"});
        total_Ingresado.value=(total_Ingresado.value-data);
        return;

    }else if(recibido===totalFac){
        //console.log("son igual");
        //ShowFormasPagoVarias.value=false;
        faltantePagos.value = 0;
        DesactivaBtnSave.value=false;
    }else {
        //console.log("son diferente");
        ShowFormasPagoVarias.value=true;
        DesactivaBtnSave.value=true;
        faltantePagos.value= (totalFac-recibido);
    } 

    if(tipo==='efectivo'){
        
        efectivoPedido.value='';
        //ListMetodoPago.value.push({idx:"0",clave:descrip,monto:data,tipo:'efectivo'});
        ListMetodoPago.value.push({id_folio_forma_pago:"0",descPlan:descrip,monto:data,tipo:'efectivo',id_forma_pago:0});
    }else if(tipo==='bono'){
        ListMetodoPago.value.push({id_folio_forma_pago:descrip.id.toString(),descPlan:descrip.descPlan,monto:data,tipo:'bono',id_forma_pago:0});
        const datanew=BonosDisponibles.value.filter(x=>x.id !=descrip.id ); 
        BonosDisponibles.value=datanew;
    }else if(tipo==='nc'){
        ListMetodoPago.value.push({id_folio_forma_pago:descrip.documento,descPlan:descrip.aplicacion,monto:data,tipo:'nc',id_forma_pago:0});
        const datanew=NotaCreditoDisponibles.value.filter(x=>x.documento !=descrip.documento ); 
        NotaCreditoDisponibles.value=datanew;        

    }else if(tipo==='dep'){
        ListMetodoPago.value.push({id_folio_forma_pago:descrip.documento,descPlan:descrip.aplicacion,monto:data,tipo:'dep',id_forma_pago:0});
        const datanew=DepositosDisponibles.value.filter(x=>x.documento !=descrip.documento ); 
        DepositosDisponibles.value=datanew; 
    }
    //console.log(ListMetodoPago.value);
    } //CAMBIOS APLICADOS EL 03-03-2026 se cierra else FIN
}
const RemoveMonto = (data:any,bono:any) => {
    //console.log(bono);
    ListMetodoPago.value = ListMetodoPago.value.filter((val,idex) =>idex !==data);
    total_Ingresado.value=total_Ingresado.value-bono.monto;
    if(total_Ingresado.value===totalFactura.value){
        
        DesactivaBtnSave.value=false;
    }else{
        DesactivaBtnSave.value=true;
    }

    if(bono.tipo=='bono'){
        BonosDisponibles.value.push({id:bono.id_folio_forma_pago,descPlan:bono.descPlan,monto:bono.monto}); 
        //console.log(BonosDisponibles.value);
    }
    if(bono.tipo=='nc'){
        NotaCreditoDisponibles.value.push({documento:bono.id_folio_forma_pago,aplicacion:bono.descPlan,monto:bono.monto}); 
        //console.log(NotaCreditoDisponibles.value);
    }
    if(bono.tipo==='dep'){
        DepositosDisponibles.value.push({documento:bono.id_folio_forma_pago,aplicacion:bono.descPlan,monto:bono.monto});
    }
    faltantePagos.value= totalFactura.value-total_Ingresado.value;
}


function useRef<T>(arg0: never[]) {
    throw new Error('Function not implemented.');
}
</script>
<style>
.msjError{
     z-index: 1100 !important;
}
</style>