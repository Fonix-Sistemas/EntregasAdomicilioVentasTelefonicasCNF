<script setup lang="ts">
import { useRouter } from 'vue-router';
import { AuthService } from '@/services/AuthService';
import { loginSchema, type AuthForm } from '@/types';
import type { FormSubmitEvent } from '@primevue/forms';
import { valibotResolver } from '@primevue/forms/resolvers/valibot';
import { reactive } from 'vue';


const router = useRouter();

const initialValues = reactive<AuthForm>({
    username: '',
    password: ''
})

const validationsResolver = valibotResolver(loginSchema);

const onSubmit = async ({ valid, values }: FormSubmitEvent) => {
    if (valid) {
        const { username, password } = values;
        const usuario = await AuthService.accessLogin({ username, password });
        const TokenF:any=usuario?.token;
        localStorage.setItem('token',TokenF);
        localStorage.setItem('usuario', JSON.stringify(usuario));
        router.push({ name: 'home' });
    }
}

</script>
<template>
    <div
        class="surface-ground flex align-items-center justify-content-center min-h-screen min-w-screen overflow-hidden">
        <div class="flex flex-column align-items-center justify-content-center" style="margin: auto;">
            <Form :initialValues :resolver="validationsResolver" @submit="onSubmit">
                <div class="w-full surface-card py-8 px-5 sm:px-8" style="border-radius: 53px">
                    <div class="text-center mb-5">
                        <img src="https://distribuidorfonix.mx/VentasMoviles/img/logof.png" alt="Fonix logo"
                            style="height: 70px; margin: auto;" class="mb-5" />
                        <div class="text-900 text-2xl font-medium mb-5 mt-5">Pedidos con entregas a domicilio CN</div>
                    </div>

                    <div class="mt-5">
                        <FormField v-slot="$field" name="username" class="flex flex-col gap-1 mb-5">
                            <label for="username" class="block font-bold mb-3">Usuario</label>
                            <InputText type="text" />
                            <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{
                                $field.error?.message }}</Message>
                        </FormField>

                        <FormField v-slot="$field" name="password" class="flex flex-col gap-1 mb-5">
                            <label for="password" class="block font-bold mb-3">Contraseña</label>
                            <InputText type="password" />
                            <Message v-if="$field?.invalid" severity="error" size="small" variant="simple">{{
                                $field.error?.message }}</Message>
                        </FormField>

                        <Button type="submit" label="Iniciar sesion" class="w-full p-3 text-xl"></Button>
                    </div>
                </div>
            </Form>
        </div>
    </div>

    <AppConfig simple />
</template>

<style scoped>
.pi-eye {
    transform: scale(1.6);
    margin-right: 1rem;
}

.pi-eye-slash {
    transform: scale(1.6);
    margin-right: 1rem;
}
</style>
