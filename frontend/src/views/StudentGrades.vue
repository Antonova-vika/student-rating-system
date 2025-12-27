<template>
  <div class="student-grades-page">
    <!-- Боковое меню -->
    <nav class="sidebar">
      <div class="sidebar-header">
        <div class="logo">
          <span class="logo-icon">
            <img src="@/icons/icons8-graduation-cap-48.png" class="icon-png" />
          </span>
        </div>
        <h2>Страница студента</h2>
      </div>

      <ul class="sidebar-menu">
        <li>
          <a href="#" class="menu-item" @click.prevent="goToDashboard">
            <span class="menu-icon">
              <img src="@/icons/icons8-главная-страница-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Главная</span>
          </a>
        </li>
        <li>
          <a href="#" class="menu-item" @click.prevent="goToProfile">
            <span class="menu-icon">
              <img src="@/icons/icons8-гость-мужчина-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мой профиль</span>
          </a>
        </li>
        <li>
          <a href="#" class="menu-item active" @click.prevent>
            <span class="menu-icon">
              <img src="@/icons/icons8-результаты-теста-30.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мои оценки</span>
          </a>
        </li>
        <li>
          <router-link to="/group-rating" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-кубок-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Рейтинг группы</span>
          </router-link>
        </li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">
            {{ getInitials(studentProfile?.fullName) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ studentProfile?.fullName || 'Студент' }}</span>
            <span class="user-group">{{ studentProfile?.groupName || 'Группа' }}</span>
          </div>
        </div>
        <button @click="logout" class="logout-btn">
          <span class="logout-icon">→</span>
          Выйти
        </button>
      </div>
    </nav>

    <!-- Основной контент -->
    <main class="main-content">
      <header class="content-header">
        <div class="header-left">
          <button @click="goBack" class="back-btn">← Назад</button>
          <h1>Мои оценки</h1>
          <p class="welcome-text">Все ваши оценки за текущий семестр</p>
        </div>
      </header>

      <!-- Статистика -->
      <div class="stats-summary">
        <div class="stat-card">
          <div class="stat-icon">
            <img src="@/icons/icons8-результаты-теста-30.png" class="icon-png" />
          </div>
          <div class="stat-info">
            <div class="stat-value">{{ averageGrade.toFixed(1) }}</div>
            <div class="stat-label">Средний балл</div>
          </div>
        </div>
        <div class="stat-card">
          <div class="stat-icon">
            <img src="@/icons/icons8-книги-32.png" class="icon-png" />
          </div>
          <div class="stat-info">
            <div class="stat-value">{{ subjectsCount }}</div>
            <div class="stat-label">Предметов</div>
          </div>
        </div>
        <div class="stat-card">
          <div class="stat-icon">
            <img src="@/icons/icons8-звезда-30.png" class="icon-png" />
          </div>
          <div class="stat-info">
            <div class="stat-value">{{ performance }}%</div>
            <div class="stat-label">Успеваемость</div>
          </div>
        </div>
      </div>

      <!-- Таблица оценок -->
      <div class="content">
        <div v-if="loading" class="loading-state">
          <div class="loading-spinner"></div>
          <p>Загрузка оценок...</p>
        </div>

        <div v-else-if="error" class="error-state">
          <div class="error-icon">⚠️</div>
          <h3>Ошибка загрузки</h3>
          <p>{{ error }}</p>
          <button @click="loadGrades" class="retry-btn">Повторить попытку</button>
        </div>

        <div v-else-if="grades.length === 0" class="no-data">
          <div class="no-data-icon">📝</div>
          <p>У вас пока нет оценок</p>
          <p class="no-data-subtext">Оценки появятся после сдачи работ</p>
        </div>

        <div v-else class="grades-table-container">
          <div class="table-wrapper">
            <table class="grades-table">
              <thead>
                <tr>
                  <th>Предмет</th>
                  <th>Оценка</th>
                  <th>Преподаватель</th>
                  <th>Дата получения</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="grade in sortedGrades" :key="grade.id_grade">
                  <td>
                    <div class="subject-cell">
                      <span class="subject-icon">
                        <img src="@/icons/icons8-книга-24.png" class="icon-png" />
                      </span>
                      {{ grade.subjectName || 'Не указан' }}
                    </div>
                  </td>
                  <td>
                    <span class="grade-badge" :class="getGradeClass(grade.score)">
                      {{ grade.score || 0 }}
                    </span>
                  </td>
                  <td>{{ grade.teacherName || 'Не назначен' }}</td>
                  <td class="date-cell">{{ formatDate(grade.dateAssigned) }}</td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="grades-info">
            <p>
              Всего оценок: <strong>{{ grades.length }}</strong>
            </p>
            <p class="last-update">Последнее обновление: {{ formatDate(new Date()) }}</p>
          </div>
        </div>
      </div>
    </main>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'StudentGrades',
  data() {
    return {
      loading: true,
      error: null,
      studentProfile: null,
      grades: [],
      averageGrade: 0,
      subjectsCount: 0,
      performance: 0,
    }
  },
  computed: {
    sortedGrades() {
      // Сортируем по дате (сначала новые)
      return [...this.grades].sort((a, b) => {
        return new Date(b.dateAssigned) - new Date(a.dateAssigned)
      })
    },
  },
  async mounted() {
    await this.loadStudentProfile()
    await this.loadGrades()
  },
  methods: {
    async loadStudentProfile() {
      try {
        const studentId = localStorage.getItem('studentId')
        const response = await api.get(`/api/Students/${studentId}`)
        this.studentProfile = response.data
      } catch (error) {
        console.error('Ошибка загрузки профиля:', error)
      }
    },

    async loadGrades() {
      try {
        this.loading = true
        this.error = null

        const studentId = localStorage.getItem('studentId')

        if (!studentId) {
          throw new Error('ID студента не найден')
        }

        const response = await api.get(`/api/Students/${studentId}/grades`)
        this.grades = response.data || []

        this.calculateStatistics()
      } catch (error) {
        console.error('Ошибка загрузки оценок:', error)
        this.error = 'Не удалось загрузить оценки. Проверьте соединение с сервером.'
      } finally {
        this.loading = false
      }
    },

    calculateStatistics() {
      if (this.grades.length > 0) {
        // Средний балл
        const totalScore = this.grades.reduce((sum, grade) => sum + (grade.score || 0), 0)
        this.averageGrade = totalScore / this.grades.length

        // Количество предметов
        const subjects = new Set(this.grades.map((g) => g.subjectName).filter(Boolean))
        this.subjectsCount = subjects.size

        // Процент успеваемости
        this.performance = Math.min(100, Math.round((this.averageGrade / 5) * 100))
      } else {
        this.averageGrade = 0
        this.subjectsCount = 0
        this.performance = 0
      }
    },

    getInitials(fullName) {
      if (!fullName) return 'С'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
    },

    getGradeClass(score) {
      if (score >= 4.5) return 'excellent'
      if (score >= 3.5) return 'good'
      if (score >= 2.5) return 'average'
      return 'poor'
    },

    formatDate(dateString) {
      if (!dateString) return 'Не указана'
      try {
        return new Date(dateString).toLocaleDateString('ru-RU')
      } catch {
        return 'Неверная дата'
      }
    },

    goBack() {
      this.$router.push('/student/dashboard')
    },

    goToDashboard() {
      this.$router.push('/student/dashboard')
    },

    goToProfile() {
      this.$router.push('/student-profile')
    },

    goToGroupRatingPage() {
      this.$router.push('/group-rating')
    },

    refreshData() {
      this.loadGrades()
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      localStorage.removeItem('userData')
      localStorage.removeItem('studentId')

      this.$router.push({ name: 'Login' })
      this.$router.push('/login')
      this.$router.push({ name: 'Login' })
    },
  },
}
</script>

<style scoped>
.student-grades-page {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
}

/* Стили бокового меню */
.sidebar {
  width: 280px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  flex-direction: column;
  box-shadow: 0 0 20px rgba(0, 0, 0, 0.1);
}

.sidebar-header {
  padding: 2rem 1.5rem 1.5rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
}

.logo {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
}

.logo-icon {
  font-size: 2rem;
  background: rgba(255, 255, 255, 0.2);
  border-radius: 10px;
  padding: 0.5rem;
}

.sidebar-header h2 {
  font-size: 1.25rem;
  font-weight: 700;
  color: white;
  margin: 0;
}

.sidebar-menu {
  flex: 1;
  padding: 1.5rem 0;
  list-style: none;
  margin: 0;
}

.menu-item {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.875rem 1.5rem;
  text-decoration: none;
  color: rgba(255, 255, 255, 0.8);
  transition: all 0.2s;
  border-left: 3px solid transparent;
  cursor: pointer;
}

.menu-item:hover {
  background: rgba(255, 255, 255, 0.1);
  color: white;
}

.menu-item.active {
  background: rgba(255, 255, 255, 0.15);
  color: white;
  border-left-color: white;
}

.menu-icon {
  font-size: 1.125rem;
}
.menu-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
}

.icon-img {
  width: 20px;
  height: 20px;
  object-fit: contain;
  filter: brightness(0) saturate(100%) invert(100%) sepia(0%) saturate(7500%) hue-rotate(155deg)
    brightness(105%) contrast(101%);
  opacity: 0.8;
  transition: all 0.2s ease;
}

.menu-item:hover .icon-img {
  opacity: 1;
  transform: scale(1.05);
}

.menu-item.active .icon-img {
  opacity: 1;
  filter: brightness(0) saturate(100%) invert(100%) sepia(0%) saturate(7500%) hue-rotate(155deg)
    brightness(105%) contrast(101%);
}

.menu-text {
  font-weight: 500;
}

.sidebar-footer {
  padding: 1.5rem;
  border-top: 1px solid rgba(255, 255, 255, 0.1);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
}

.user-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-weight: 600;
  font-size: 0.875rem;
  backdrop-filter: blur(10px);
}

.user-details {
  flex: 1;
}

.user-name {
  display: block;
  font-weight: 600;
  color: white;
  font-size: 0.875rem;
}

.user-group {
  display: block;
  color: rgba(255, 255, 255, 0.7);
  font-size: 0.75rem;
}

.logout-btn {
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.75rem;
  background: rgba(255, 255, 255, 0.1);
  border: 1px solid rgba(255, 255, 255, 0.2);
  border-radius: 8px;
  color: white;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  backdrop-filter: blur(10px);
}

.logout-btn:hover {
  background: rgba(255, 255, 255, 0.2);
  transform: translateY(-1px);
}

/* Основной контент */
.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: auto;
}

.content-header {
  background: white;
  padding: 1.5rem 2rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.header-left {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.back-btn {
  padding: 0.5rem 1rem;
  background: #e2e8f0;
  border: none;
  border-radius: 6px;
  color: #475569;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.back-btn:hover {
  background: #cbd5e1;
}

.header-left h1 {
  font-size: 1.5rem;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 0.25rem 0;
}

.welcome-text {
  color: #64748b;
  margin: 0;
}

.header-actions {
  display: flex;
  gap: 1rem;
}

.refresh-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 1rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border: none;
  border-radius: 8px;
  color: white;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.refresh-btn:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

/* Статистика */
.stats-summary {
  display: flex;
  gap: 1.5rem;
  padding: 1.5rem 2rem;
}

.stat-card {
  flex: 1;
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
  display: flex;
  align-items: center;
  gap: 1rem;
  transition: transform 0.2s;
}

.stat-card:hover {
  transform: translateY(-2px);
}

.stat-icon {
  font-size: 2rem;
  background: linear-gradient(135deg, #667eea20 0%, #764ba220 100%);
  width: 60px;
  height: 60px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.stat-info {
  flex: 1;
}

.stat-value {
  font-size: 2rem;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 0.25rem 0;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.stat-label {
  font-size: 0.875rem;
  color: #64748b;
  margin: 0;
}

/* Таблица оценок */
.content {
  padding: 0 2rem 2rem;
  flex: 1;
}

.grades-table-container {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
}

.table-wrapper {
  overflow-x: auto;
}

.grades-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 600px;
}

.grades-table th {
  background: #f8fafc;
  padding: 1rem;
  text-align: left;
  font-size: 0.875rem;
  font-weight: 600;
  color: #475569;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  border-bottom: 1px solid #e2e8f0;
}

.grades-table td {
  padding: 1rem;
  border-bottom: 1px solid #f1f5f9;
  transition: background 0.2s;
}

.grades-table tr:hover td {
  background: #f8fafc;
}

.subject-cell {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.subject-icon {
  font-size: 1.125rem;
}

.grade-badge {
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-weight: 600;
  font-size: 0.875rem;
  display: inline-block;
  min-width: 40px;
  text-align: center;
}

.grade-badge.excellent {
  background: #dcfce7;
  color: #166534;
}

.grade-badge.good {
  background: #dbeafe;
  color: #1e40af;
}

.grade-badge.average {
  background: #fef3c7;
  color: #92400e;
}

.grade-badge.poor {
  background: #fee2e2;
  color: #991b1b;
}

.date-cell {
  color: #64748b;
  font-size: 0.875rem;
}

.grades-info {
  padding: 1rem 1.5rem;
  border-top: 1px solid #e2e8f0;
  background: #f8fafc;
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 0.875rem;
  color: #64748b;
}

.last-update {
  font-style: italic;
}

/* Сообщения о загрузке и ошибках */
.loading-state,
.error-state,
.no-data {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 4rem 2rem;
  text-align: center;
  background: white;
  border-radius: 12px;
  margin-top: 1rem;
}

.loading-spinner {
  width: 40px;
  height: 40px;
  border: 3px solid #e2e8f0;
  border-top: 3px solid #667eea;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  margin-bottom: 1rem;
}

@keyframes spin {
  0% {
    transform: rotate(0deg);
  }
  100% {
    transform: rotate(360deg);
  }
}

.error-icon,
.no-data-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.7;
}

.no-data-subtext {
  font-size: 0.875rem;
  color: #94a3b8;
  margin-top: 0.5rem;
}

.retry-btn {
  margin-top: 1rem;
  padding: 0.75rem 1.5rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.retry-btn:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

/* Адаптивность */
@media (max-width: 1024px) {
  .sidebar {
    width: 240px;
  }
}

@media (max-width: 768px) {
  .student-grades-page {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .stats-summary {
    flex-direction: column;
    padding: 1rem;
  }

  .content {
    padding: 0 1rem 1rem;
  }

  .content-header {
    flex-direction: column;
    gap: 1rem;
    align-items: flex-start;
  }

  .header-left {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }

  .back-btn {
    align-self: flex-start;
  }
}
</style>
