import api from './api'

export const authService = {
  async login(credentials) {
    console.log('🔐 Auth Service - отправка запроса:', credentials)

    // Правильный эндпоинт согласно вашему Swagger
    const response = await api.post('/api/Auth/login', credentials)

    console.log('🔐 Auth Service - ответ:', response.data)
    return response.data
  },

  logout() {
    localStorage.removeItem('authToken')
    localStorage.removeItem('userRole')
    localStorage.removeItem('userData')
  },
}
