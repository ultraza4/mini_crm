import axios from 'axios';

const api = axios.create({
    baseURL: 'http://localhost:5230/api', // We started backend on 5230
    headers: {
        'Content-Type': 'application/json'
    }
});

export default api;
