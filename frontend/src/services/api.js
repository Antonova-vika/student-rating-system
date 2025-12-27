import axios from 'axios'

const api = axios.create({
  baseURL: 'https://localhost:7049',
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Добавляем токен авторизации к каждому запросу
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('authToken')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    console.log('🚀 API Request:', config.method?.toUpperCase(), config.url)
    return config
  },
  (error) => {
    console.error('❌ Request error:', error)
    return Promise.reject(error)
  },
)

api.interceptors.response.use(
  (response) => {
    console.log('✅ API Response:', response.status, response.config.url)
    return response
  },
  (error) => {
    console.error('❌ Response error:', error.response?.status, error.message)
    if (error.response?.status === 401) {
      // Перенаправляем на страницу логина если не авторизован
      localStorage.removeItem('authToken')
      window.location.href = '/'
    }
    return Promise.reject(error)
  },
)

export default api
