import { ref } from "vue";

export default function useMenuRoles(){
    const usuario=ref(JSON.parse(localStorage.getItem("usuario")!));

    const menu=ref([
    {
        label: 'Home',
        items: [{ label: 'Dashboard', icon: 'pi pi-fw pi-home', to: '/' }]
    },
    {
        label: 'Pages',
        icon: 'pi pi-fw pi-briefcase',
        to: '/pages',
        items: [
            {
                label: 'Pedidos',
                icon: 'pi pi-fw pi-shop',
                to: '/pedidos',
                visible:(usuario.value.id_perfil===1 || usuario.value.id_perfil===6)?true:false
            },
            {
                label: 'Pedidos para facturar',
                icon: 'pi pi-fw pi-inbox',
                to: '/pedidosEntregados',
                visible:(usuario.value.id_perfil===1 || usuario.value.id_perfil===5)?true:false
            },
            {
                label: 'Reporte Entregados',
                icon: 'pi pi-fw pi-book',
                to: '/reportePedidos',
                visible:(usuario.value.id_perfil===1 || usuario.value.id_perfil===6)?true:false
            },
            
        ]
    },
    
    {
        label: 'Pedidos VT CN',
        icon: 'pi pi-fw pi-briefcase',
        to: '/pagesCN',
        items: [
            {
                label: 'Pedidos VT',
                icon: 'pi pi-fw pi-file-arrow-up',
                to: '/pedidosVTCN',
                visible:(usuario.value.id_perfil===1 || usuario.value.id_perfil===7)?true:false
            },
            {
                label: 'Modificar pedidos',
                icon: 'pi pi-fw pi-pen-to-square',
                to: '/PedidoVTCN',
                visible:(usuario.value.id_perfil===1 || usuario.value.id_perfil===7)?true:false
            },
            {
                label: 'Formas Pago Pedido',
                icon: 'pi pi-fw pi-file-arrow-up',
                to: '/pedidosFormaPago',
                visible:(usuario.value.id_perfil===1 || usuario.value.id_perfil===7)?true:false
            },
        ]
    }
    
    
]);
    return {menu}
}