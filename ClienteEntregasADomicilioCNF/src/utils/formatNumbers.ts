export function formatNumber(cantidad: string) {
    const cantidadNum = parseFloat(cantidad);
    return cantidadNum.toFixed(2);
}

export function formatMoney(cantidad: string) {
    const cantidadNum = parseFloat(cantidad);
    return new Intl.NumberFormat('es-MX', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(cantidadNum);
}

export function formatCantidades(cantidad: string) {
    const cleaned = cantidad.replace(/,/g, "");  
    const num = parseFloat(cleaned);      
    const resultado=  num.toFixed(2); 
    return resultado;
}
export function formatBoleano(valor: boolean) {
    if(valor===true){
        return 'Si';
    }else{
        return 'No';
    }
}