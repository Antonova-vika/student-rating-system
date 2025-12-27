import { defineStore } from 'pinia'
import { authService } from '@/services/authService'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: null,
    token: localStorage.getItem('authToken'),
    isAuthenticated: !!localStorage.getItem('authToken'),
    userRole: localStorage.getItem('userRole'),
  }),

  actions: {
    async login(credentials) {
      const response = await authService.login(credentials)

      this.user = response.user
      this.token = response.token
      this.isAuthenticated = true
      this.userRole = credentials.role

      localStorage.setItem('authToken', response.token)
      localStorage.setItem('userRole', credentials.role)
      localStorage.setItem('userData', JSON.stringify(response.user))

      return response
    },

    logout() {
      this.user = null
      this.token = null
      this.isAuthenticated = false
      this.userRole = null
      authService.logout()
    },
  },
})
