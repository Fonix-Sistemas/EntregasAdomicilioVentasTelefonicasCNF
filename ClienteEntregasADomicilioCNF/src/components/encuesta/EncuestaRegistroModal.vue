<template>
    <Dialog :visible="visible" 
    :modal="true" 
    :header="modoTitulo" @update:visible="emits('update:visible', $event)" :style="{ width: '500px' }">
        <div class="flex">
            <Form :initialValues :resolver="validationsResolver" @submit="onSubmit" 
            class="flex flex-col gap-4 w-full">
                <FormField v-slot="$field" name="titulo" class="flex flex-col gap-1">
                    <label for="titulo" class="block font-bold mb-3">Titulo</label>
                    <InputText type="text" />
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>

                <FormField v-slot="$field" name="descripcion" class="flex flex-col gap-1">
                    <label for="descripcion" class="block font-bold mb-3">Descripción</label>
                    <Textarea />
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>

                <FormField v-slot="$field" name="fechaInicio" class="flex flex-col gap-1">
                    <label for="fechaInicio" class="block font-bold mb-3">Fecha de Inicio</label>
                    <DatePicker dateFormat="yy-mm-dd" />
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>

                <FormField v-slot="$field" name="fechaFin" class="flex flex-col gap-1">
                    <label for="fechaFin" class="block font-bold mb-3">Fecha Final</label>
                    <DatePicker dateFormat="yy-mm-dd" />
                    <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{ $field.error?.message }}</Message>
                </FormField>
                <div class="grid grid-cols-2 gap-3">
                    <Button label="Cancelar" icon="pi pi-times" class="p-button-text" @click="closeModal" />
                    <Button type="submit" :label="submitBtnLable" />
                </div>
                
            </Form>
        </div>
    </Dialog>
</template>

<script setup lang="ts">
import { computed, reactive, watch, ref } from 'vue';
import type { FormSubmitEvent } from '@primevue/forms';
import { valibotResolver } from '@primevue/forms/resolvers/valibot';
import { encuestaRequestShema, type Encuesta } from '@/types';
import { Textarea } from 'primevue';

interface EncuestaRegistroModalProps {
    visible: boolean;
    mode: 'create' | 'edit',
    encuesta: Encuesta | null
}

const props = withDefaults(defineProps<EncuestaRegistroModalProps>(),{
    encuesta:null
});

const emits = defineEmits(['update:visible', 'save']);

let initialValues = reactive<Encuesta>({
    titulo:'',
    descripcion: '',
    fechaInicio:new Date(),
    fechaFin:new Date()
});

const validationsResolver = valibotResolver(encuestaRequestShema);

const encuestaLocal = ref<Encuesta>({ ...initialValues });

const modoTitulo = computed(() => {
    return props.mode === 'create' ? 'Nueva Encuesta': 'Actualizar';
})

const submitBtnLable = computed(() => props.mode === 'create' ? 'Guardar' : 'Actualizar');

const onSubmit = ({valid, values}:FormSubmitEvent) => {
    if(valid){
        emits('save', values);
        closeModal();
    }
}

const closeModal = () => {
    emits('update:visible', false);
}


watch(() => props.encuesta, (newEncuesta) => {
    if(newEncuesta){
        initialValues = newEncuesta
    }else{
        initialValues = encuestaLocal.value
    }
},{ immediate:true })
</script>