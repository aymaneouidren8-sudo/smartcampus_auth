import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5267/api',
});

// INTERCEPTEUR : Ajoute le token automatiquement à chaque requête
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
}, (error) => {
  return Promise.reject(error);
});

export default api;