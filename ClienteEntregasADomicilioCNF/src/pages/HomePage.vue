<script setup lang="ts">
import { ref, onMounted, computed } from "vue";
import Chart from 'primevue/chart';
import type { Pedido} from '@/types';
import { PedidoService } from '@/services/PedidoService';


const Pedidos = ref<Pedido[]>([]);
const chartData = ref();
const chartOptions = ref();

onMounted(async() => {
    await onLoad();
    chartData.value = setChartData();
    chartOptions.value = setChartOptions();
});



const onLoad = async () => {
    await PedidoService.obtenerPedidos().then(res => {
        Pedidos.value = res;
    });
}

const Centregados = computed(() => Pedidos.value.filter(datos=>datos.estatus === "1").length);
const Ccancelados = computed(() => Pedidos.value.filter(datos=>datos.estatus === "3").length);
const Cprogramados = computed(() => Pedidos.value.filter(datos=>datos.estatus === "2").length);
const Cpendientes = computed(() => Pedidos.value.filter(datos=>datos.estatus === null).length);

const setChartData = () => {
    return {
        labels: ['Pendientes','Programados','Entregados',  'Cancelados'],
        datasets: [
            {
                label: 'Pedidos',
                data: [Cpendientes.value,Cprogramados.value, Centregados.value, Ccancelados.value],
                backgroundColor: ['rgba(255, 251, 0, 0.2)','rgba(249, 115, 22, 0.2)', 'rgba(6, 182, 212, 0.2)', 'rgb(107, 114, 128, 0.2)'],
                borderColor: ['rgb(249, 115, 22)', 'rgb(6, 182, 212)', 'rgb(107, 114, 128)'],
                borderWidth: 1
            }
        ]
    };
};
const setChartOptions = () => {
    const documentStyle = getComputedStyle(document.documentElement);
    const textColor = documentStyle.getPropertyValue('--p-text-color');
    const textColorSecondary = documentStyle.getPropertyValue('--p-text-muted-color');
    const surfaceBorder = documentStyle.getPropertyValue('--p-content-border-color');

    return {
        plugins: {
            legend: {
                labels: {
                    color: textColor
                }
            }
        },
        scales: {
            x: {
                ticks: {
                    color: textColorSecondary
                },
                grid: {
                    color: surfaceBorder
                }
            },
            y: {
                beginAtZero: true,
                ticks: {
                    color: textColorSecondary
                },
                grid: {
                    color: surfaceBorder
                }
            }
        }
    };
}
</script>

<template>
    <div class="card">
        <Chart type="bar" :data="chartData" :options="chartOptions" />
    </div>
</template>

<style scoped></style>
