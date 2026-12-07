import { format } from 'date-fns';

export function formatDate(fecha:any){
    return format(fecha, 'yyyy-MM-dd')
}