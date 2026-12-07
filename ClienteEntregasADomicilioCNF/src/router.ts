import { createRouter, createWebHistory } from "vue-router";
import AppLayout from "@/layout/AppLayout.vue";
import validToken from "./utils/validToken";


const mode = import.meta.env.DEV === true ? "/" : "/EntregasADomicilio/";

const router = createRouter({
    history: createWebHistory(mode),
    routes: [
        {
            path: '/',
            component: AppLayout,
            meta: { auth:true },  // auth puede ser cualquier nombre
            children: [
                {
                    path: '/',
                    name: 'home',
                    component: () => import('@/pages/HomePage.vue')
                },
                {
                    path: '/pedidos',
                    name: 'pedidos',
                    component: () => import('@/pages/pedidos/PedidosPage.vue') 
                },
                {
                    path: '/pedidosEntregados',
                    name: 'pedidosEntregados',
                    component: () => import('@/pages/pedidos/pedidosEntregadosPage.vue') 
                },
                {
                    path: '/reportePedidos',
                    name: 'reportePedidos',
                    component: () => import('@/pages/pedidos/ReportePedidosPage.vue') 
                },
                
                {
                    path: '/pedidosFormaPago',
                    name: 'pedidosFormaPago',
                    component: () => import('@/pagesCN/pedidosCN/PedidosFormaPagoDefinidas.vue') 
                },
                {
                    path: '/pedidosVTCN',
                    name: 'pedidosVTCN',
                    component: () => import('@/pagesCN/pedidosCN/pedidosvtPage.vue') 
                },
                {
                    path: '/pedidoVTCN',
                    name: 'pedidoVTCN',
                    component: () => import('@/pagesCN/pedidosCN/pedidovtPage.vue') 
                },
            ]
        },
        {
            path: '/login',
            name: 'login',
            component: () => import('@/pages/login/loginPage.vue'),
        },
        {
            path: '/:pathMatch(.*)*',
            redirect: '/login',
        }
    ]
});
//guard ruta
router.beforeEach((to, from, next) => {
    if(to.matched.some(record => record.meta.auth)){
        //validar token
        const tokenVal = validToken();
        if(!tokenVal){
            next({ name: 'login' });
        }else{
            next();
        }
    }else{
        next();
    }
});

export default router;