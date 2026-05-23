import axios from 'axios';

const api = axios.create({
  baseURL: 'https://localhost:7080/api', // Tùy chỉnh theo port của backend
  headers: {
    'Content-Type': 'application/json'
  }
});

// Interceptor gắn Token
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('jwt_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
}, (error) => {
  return Promise.reject(error);
});

export default api;
