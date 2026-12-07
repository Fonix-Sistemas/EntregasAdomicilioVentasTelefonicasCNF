import api from "@/config/apiConfig";
import type { Encuesta, EncuestaRequest } from "@/types";

export class EncuestaService {
    static async obtenerEncuestas(){
        const { data } = await api.get<Encuesta[]>('/ObtenerEncuesta');
        return data;
    }

    static async guardarEncuesta(form:EncuestaRequest){
        await api.post('/encuestas', form);
    }
}