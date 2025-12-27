<template>
  <div class="login-container">
    <div class="login-card">
      <h2>Система рейтинга студентов</h2>
      <div class="role-selector">
        <label>Выберите роль:</label>
        <select v-model="selectedRole" @change="clearFields">
          <option value="student">Студент</option>
          <option value="teacher">Преподаватель</option>
          <option value="admin">Администратор</option>
        </select>
      </div>

      <!-- Форма для СТУДЕНТА -->
      <div v-if="selectedRole === 'student'" class="login-form">
        <input v-model="studentEmail" placeholder="Введите ваш email" type="email" />
        <input v-model="password" placeholder="Пароль" type="password" />
      </div>

      <!-- Форма для ПРЕПОДАВАТЕЛЯ -->
      <div v-if="selectedRole === 'teacher'" class="login-form">
        <input v-model="teacherLastName" placeholder="Фамилия" />
        <input v-model="teacherFirstName" placeholder="Имя" />
        <input v-model="teacherMiddleName" placeholder="Отчество" />
        <input v-model="password" placeholder="Пароль" type="password" />
      </div>

      <!-- Форма для АДМИНА -->
      <div v-if="selectedRole === 'admin'" class="login-form">
        <input v-model="adminUsername" placeholder="Username" />
        <input v-model="password" placeholder="Пароль" type="password" />
      </div>

      <button @click="handleLogin" class="login-btn" :disabled="isLoading">
        {{ isLoading ? 'Вход...' : 'Войти' }}
      </button>

      <div v-if="error" class="error-message">
        {{ error }}
      </div>

      <!-- Подсказка для тестирования -->
    </div>
  </div>
</template>

<script>
export default {
  name: 'LoginPage',
  data() {
    return {
      selectedRole: 'student',
      studentEmail: '',
      teacherLastName: '',
      teacherFirstName: '',
      teacherMiddleName: '',
      adminUsername: '',
      password: '123456',
      error: '',
      isLoading: false,
    }
  },
  methods: {
    clearFields() {
      this.studentEmail = ''
      this.teacherLastName = ''
      this.teacherFirstName = ''
      this.teacherMiddleName = ''
      this.adminUsername = ''
      this.password = '123456'
      this.error = ''
    },

    async handleLogin() {
      this.isLoading = true
      this.error = ''

      try {
        // Общие проверки
        if (!this.password) {
          throw new Error('Введите пароль')
        }

        if (this.password !== '123456') {
          throw new Error('Неверный пароль. Для тестирования используйте "123456"')
        }

        // Для студентов
        if (this.selectedRole === 'student') {
          await this.loginStudent()
        }
        // Для преподавателей
        else if (this.selectedRole === 'teacher') {
          await this.loginTeacher()
        }
        // Для администраторов
        else if (this.selectedRole === 'admin') {
          await this.loginAdmin()
        }
      } catch (error) {
        console.error(' Ошибка входа:', error)
        this.error = `Ошибка: ${error.message}`
        localStorage.clear()
      } finally {
        this.isLoading = false
      }
    },

    async loginStudent() {
      if (!this.studentEmail) {
        throw new Error('Введите email')
      }

      const loginEmail = this.studentEmail.toLowerCase().trim()

      // Получаем список студентов
      const response = await fetch('https://localhost:7049/api/Students')
      if (!response.ok) {
        throw new Error('Не удалось получить список студентов')
      }

      const students = await response.json()
      const student = students.find((s) => s.email && s.email.toLowerCase() === loginEmail)

      if (!student) {
        throw new Error(`Студент с email ${loginEmail} не найден`)
      }

      const studentId = student.iD_student || student.ID_student || student.id_student || student.id
      if (!studentId) {
        throw new Error('ID студента не найден в данных')
      }

      // Сохраняем данные
      localStorage.setItem('authToken', 'student-token')
      localStorage.setItem('userRole', 'student')
      localStorage.setItem('studentId', studentId.toString())
      localStorage.setItem('userEmail', this.studentEmail)
      localStorage.setItem('userData', JSON.stringify(student))
      localStorage.setItem(
        'userFullName',
        student.fullName || `${student.lastName} ${student.firstName}`,
      )

      console.log(' Студент успешно вошел:', student)
      this.$router.push('/student/dashboard')
    },

    async loginTeacher() {
      // Проверяем заполненность полей
      if (!this.teacherLastName || !this.teacherFirstName) {
        throw new Error('Введите фамилию и имя преподавателя')
      }

      // Формируем ФИО для поиска
      const fullName =
        `${this.teacherLastName} ${this.teacherFirstName} ${this.teacherMiddleName || ''}`.trim()

      // Получаем список преподавателей с API
      const response = await fetch('https://localhost:7049/api/Teachers')
      if (!response.ok) {
        throw new Error('Не удалось получить список преподавателей')
      }

      const teachers = await response.json()
      console.log(' Все преподаватели:', teachers)

      // Ищем преподавателя по ФИО
      const teacher = teachers.find((t) => {
        if (!t) return false

        // Создаем полное имя преподавателя из разных вариантов полей
        const teacherFullName =
          t.fullName || `${t.lastName || ''} ${t.firstName || ''} ${t.middleName || ''}`.trim()

        // Также проверяем отдельные поля
        const matchesFullName = teacherFullName.toLowerCase() === fullName.toLowerCase()
        const matchesIndividual =
          t.lastName &&
          t.firstName &&
          t.lastName.toLowerCase() === this.teacherLastName.toLowerCase() &&
          t.firstName.toLowerCase() === this.teacherFirstName.toLowerCase() &&
          (!this.teacherMiddleName ||
            !t.middleName ||
            t.middleName.toLowerCase() === this.teacherMiddleName.toLowerCase())

        return matchesFullName || matchesIndividual
      })

      if (!teacher) {
        throw new Error(`Преподаватель "${fullName}" не найден`)
      }

      // Получаем ID преподавателя
      const teacherId = teacher.iD_teacher || teacher.ID_teacher || teacher.id_teacher || teacher.id
      if (!teacherId) {
        throw new Error('ID преподавателя не найден в данных')
      }

      console.log(' Найден преподаватель:', teacher)

      // Сохраняем данные
      localStorage.setItem('authToken', 'teacher-token')
      localStorage.setItem('userRole', 'teacher')
      localStorage.setItem('teacherId', teacherId.toString())
      localStorage.setItem('userFullName', teacher.fullName || fullName)
      localStorage.setItem('userData', JSON.stringify(teacher))

      console.log(' Данные преподавателя сохранены:', {
        teacherId: localStorage.getItem('teacherId'),
        userRole: localStorage.getItem('userRole'),
        userFullName: localStorage.getItem('userFullName'),
      })

      this.$router.push('/teacher/dashboard')
    },

    async loginAdmin() {
      if (!this.adminUsername) {
        throw new Error('Введите логин администратора')
      }

      localStorage.setItem('authToken', 'admin-token')
      localStorage.setItem('userRole', 'admin')
      localStorage.setItem('adminUsername', this.adminUsername)
      localStorage.setItem(
        'userData',
        JSON.stringify({
          username: this.adminUsername,
          role: 'admin',
        }),
      )

      this.$router.push('/admin/dashboard')
    },

    getCredentials() {
      switch (this.selectedRole) {
        case 'student':
          return {
            username: this.studentEmail,
            password: this.password,
          }
        case 'teacher':
          return {
            username:
              `${this.teacherLastName} ${this.teacherFirstName} ${this.teacherMiddleName}`.trim(),
            password: this.password,
          }
        case 'admin':
          return {
            username: this.adminUsername,
            password: this.password,
          }
      }
    },
  },
}
</script>

<style scoped>
.login-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.login-card {
  background: white;
  padding: 2rem;
  border-radius: 10px;
  box-shadow: 0 10px 25px rgba(0, 0, 0, 0.2);
  width: 400px;
}

h2 {
  text-align: center;
  margin-bottom: 1.5rem;
  color: #333;
}

.role-selector {
  margin-bottom: 1rem;
}

.role-selector label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: bold;
}

.role-selector select {
  width: 100%;
  padding: 0.5rem;
  border: 1px solid #ddd;
  border-radius: 5px;
}

.login-form input {
  width: 100%;
  padding: 0.75rem;
  margin-bottom: 1rem;
  border: 1px solid #ddd;
  border-radius: 5px;
  font-size: 1rem;
}

.login-btn {
  width: 100%;
  padding: 0.75rem;
  background: #4caf50;
  color: white;
  border: none;
  border-radius: 5px;
  font-size: 1rem;
  cursor: pointer;
}

.login-btn:hover:not(:disabled) {
  background: #45a049;
}

.login-btn:disabled {
  background: #cccccc;
  cursor: not-allowed;
}

.error-message {
  color: red;
  text-align: center;
  margin-top: 1rem;
  padding: 0.5rem;
  background: #ffeaea;
  border-radius: 5px;
}

.test-hint {
  margin-top: 1rem;
  padding: 1rem;
  background: #f8f9fa;
  border-radius: 5px;
  font-size: 0.8rem;
}

.test-hint p {
  margin: 0.2rem 0;
}
</style>
