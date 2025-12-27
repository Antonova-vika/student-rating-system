import api from './api'

export const userService = {
  // Получить всех пользователей
  async getAllUsers() {
    const response = await api.get('/admin/users')
    return response.data
  },

  // Создать пользователя
  async createUser(userData) {
    const response = await api.post('/admin/users', userData)
    return response.data
  },

  // Массовое создание пользователей
  async bulkCreateUsers(users) {
    const response = await api.post('/admin/users/bulk', users)
    return response.data
  },

  // Сбросить пароль
  async resetPassword(userId) {
    const response = await api.post(`/admin/users/${userId}/reset-password`)
    return response.data
  },
  // В userService.js добавьте:
  async getStudentDashboard(studentId) {
    const response = await api.get(`/students/${studentId}/dashboard`)
    return response.data
  },

  async getStudentGrades(studentId) {
    const response = await api.get(`/students/${studentId}/grades`)
    return response.data
  },
}
