import './assets/main.css'

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import PrimeVue from 'primevue/config'
import ToastService from 'primevue/toastservice'
import Aura from '@primeuix/themes/aura'
import router from '@/router'
import App from './App.vue'

import '@/assets/styles.scss'

const app = createApp(App)
const pinia = createPinia()

app.use(router)
app.use(pinia)
app.use(PrimeVue,{
    ripple:true,
    theme:{
        preset: Aura,
        options:{
            darkModeSelector:false || 'none'
        }
    }
})
app.use(ToastService);


app.mount('#app')
