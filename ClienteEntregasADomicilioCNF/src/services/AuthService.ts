import api from "@/config/apiConfig";

import type { AuthForm, Usuario } from "@/types";


export class AuthService {

    
    
    static async accessLogin(request:AuthForm){
        try{
            const { data } = await api.post<Usuario>('/auth/login', request);
            //console.log(data);
            return data;
            //await this.setCurrentUser(data);
        }catch(error){
            //console.log(error);
        }
    }
    
}