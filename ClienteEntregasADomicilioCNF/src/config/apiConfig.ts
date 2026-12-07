import axios from "axios";
import router from '@/router';

const api = axios.create({
    baseURL: import.meta.env.DEV === true ? import.meta.env.VITE_BASE_URL_DEV : import.meta.env.VITE_BASE_URL,
    headers:{
        "Content-Type": "application/json"
    }
});

api.interceptors.request.use((config) => {
    const token =localStorage.getItem('token'); //JSON.parse(localStorage.getItem('usuario')!)

    if(token){
        config.headers['Authorization'] = `Bearer ${token}`;
    }
    return config;
},(error) => {
    return Promise.reject(error);
})

/* api.interceptors.response.use((resp) => (resp),
(error) => {
    if(error.response.status === 401){
        localStorage.removeItem('usuario');
        localStorage.clear();
        router.push({ name: 'login' })
    }
    return Promise.reject(error)
}) */

export default api;