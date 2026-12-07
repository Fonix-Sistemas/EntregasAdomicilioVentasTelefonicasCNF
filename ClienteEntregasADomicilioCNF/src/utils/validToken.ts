import { jwtDecode } from 'jwt-decode'

export default function validToken(){
    const token = localStorage.getItem('token');

    if(!token) return false;

    const tokenDecode = jwtDecode(token) as any;
    const tiempo = Date.now() / 1000;

    return tokenDecode.exp > tiempo;
}