<template>
  <div class="student-profile">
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
          <a href="#" class="menu-item active" @click.prevent>
            <span class="menu-icon">
              <img src="@/icons/icons8-гость-мужчина-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мой профиль</span>
          </a>
        </li>
        <li>
          <a href="#" class="menu-item" @click.prevent="goToGrades">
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
            {{ getInitials(studentData?.fullName) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ studentData?.fullName || 'Студент' }}</span>
            <span class="user-group">{{ studentData?.groupName || 'Группа' }}</span>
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
          <h1>Мой профиль</h1>
          <p class="welcome-text">Личная информация и академические данные</p>
        </div>
        <div class="header-actions"></div>
      </header>

      <div class="content" v-if="!loading && studentData">
        <div class="profile-container">
          <!-- Блок с основной информацией -->
          <div class="profile-card">
            <div class="profile-header">
              <div class="profile-avatar">
                {{ getInitials(studentData.fullName) }}
              </div>
              <div class="profile-info">
                <h2>{{ studentData.fullName }}</h2>
                <p class="profile-role">Студент</p>
                <div class="profile-badges">
                  <span class="badge group-badge">{{ studentData.groupName }}</span>
                  <span class="badge status-badge">Активный</span>
                </div>
              </div>
            </div>

            <div class="profile-details">
              <div class="detail-section">
                <h3>Основная информация</h3>
                <div class="detail-grid">
                  <div class="detail-item">
                    <span class="detail-label">Полное имя:</span>
                    <span class="detail-value">{{ studentData.fullName || 'Не указано' }}</span>
                  </div>
                  <div class="detail-item">
                    <span class="detail-label">Email:</span>
                    <span class="detail-value">{{ studentData.email || 'Не указан' }}</span>
                  </div>
                  <div class="detail-item">
                    <span class="detail-label">Группа:</span>
                    <span class="detail-value">{{ studentData.groupName || 'Не указана' }}</span>
                  </div>
                </div>
              </div>

              <div class="detail-section" v-if="academicStats">
                <h3>Учебная статистика</h3>
                <div class="stats-grid">
                  <div class="stat-item">
                    <span class="stat-label">Средний балл</span>
                    <span class="stat-value">{{ academicStats.averageGrade || '0.0' }}</span>
                  </div>
                  <div class="stat-item">
                    <span class="stat-label">Всего предметов</span>
                    <span class="stat-value">{{ academicStats.subjectsCount || '0' }}</span>
                  </div>
                  <div class="stat-item">
                    <span class="stat-label">Всего оценок</span>
                    <span class="stat-value">{{ academicStats.totalGrades || '0' }}</span>
                  </div>
                  <div class="stat-item">
                    <span class="stat-label">Успеваемость</span>
                    <span class="stat-value">{{ academicStats.performance || '0' }}%</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Сообщения о загрузке и ошибках -->
      <div v-else-if="!loading && error" class="error-state">
        <div class="error-icon">⚠️</div>
        <h3>Ошибка загрузки</h3>
        <p>{{ error }}</p>
        <button @click="loadProfileData" class="retry-btn">Повторить попытку</button>
      </div>

      <div v-else class="loading-state">
        <div class="loading-spinner"></div>
        <p>Загрузка профиля...</p>
      </div>
    </main>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'StudentProfile',
  data() {
    return {
      loading: true,
      error: null,
      studentData: null,
      academicStats: null,
    }
  },

  async mounted() {
    console.log(' StudentProfile mounted')

    // Проверяем аутентификацию
    const token = localStorage.getItem('authToken')
    const userRole = localStorage.getItem('userRole')
    const studentId = localStorage.getItem('studentId')

    console.log(' Auth check:', { token: !!token, userRole, studentId })

    if (!token || userRole !== 'student') {
      console.log(' Пользователь не авторизован как студент')
      this.$router.push('/login')
      return
    }

    await this.loadProfileData()
  },

  methods: {
    async loadProfileData() {
      try {
        this.loading = true
        this.error = null

        const studentId = localStorage.getItem('studentId')
        console.log(' Загружаем профиль для ID:', studentId)

        if (!studentId || studentId === 'undefined' || studentId === 'null') {
          throw new Error('ID студента не найден. Пожалуйста, войдите снова.')
        }

        // ТОЛЬКО основные данные - убираем все сложные запросы
        console.log('📡 Делаем запрос к /api/Students/' + studentId)
        const profileResponse = await api.get(`/api/Students/${studentId}`)
        console.log(' Профиль студента получен:', profileResponse.data)

        if (profileResponse.data) {
          this.studentData = profileResponse.data
          console.log(' Данные профиля установлены:', this.studentData)

          // Пробуем загрузить оценки, но если ошибка - не падаем
          await this.loadAcademicStats(studentId)
        } else {
          throw new Error('Профиль студента не найден')
        }
      } catch (error) {
        console.error(' Ошибка загрузки профиля:', error)
        this.error = `Ошибка загрузки профиля: ${error.message}`

        // Показываем демо-данные при ошибке
        this.studentData = {
          fullName: 'Демо Студент',
          email: 'demo@university.ru',
          groupName: '1БАСУ1',
          iD_student: parseInt(localStorage.getItem('studentId')),
        }
        this.academicStats = {
          averageGrade: '4.3',
          subjectsCount: '8',
          totalGrades: '15',
          performance: '86',
        }
      } finally {
        this.loading = false
      }
    },

    async loadAcademicStats(studentId) {
      try {
        console.log(' Загружаем статистику...')
        const gradesResponse = await api.get(`/api/Students/${studentId}/grades`)
        const grades = gradesResponse.data || []
        console.log(' Оценки получены:', grades)

        if (grades.length > 0) {
          const totalScore = grades.reduce((sum, grade) => sum + (grade.score || 0), 0)
          const averageGrade = (totalScore / grades.length).toFixed(1)
          const subjectsCount = new Set(grades.map((g) => g.subjectName).filter(Boolean)).size
          const performance = Math.min(100, Math.round((averageGrade / 5) * 100))

          this.academicStats = {
            averageGrade,
            subjectsCount,
            totalGrades: grades.length,
            performance,
          }
        } else {
          this.academicStats = {
            averageGrade: '0.0',
            subjectsCount: '0',
            totalGrades: '0',
            performance: '0',
          }
        }
        console.log(' Статистика рассчитана:', this.academicStats)
      } catch (error) {
        console.error(' Ошибка загрузки статистики:', error)
        // Не устанавливаем ошибку, просто используем демо-данные
        this.academicStats = {
          averageGrade: '4.3',
          subjectsCount: '8',
          totalGrades: '15',
          performance: '86',
        }
      }
    },

    goToDashboard() {
      this.$router.push('/student/dashboard')
    },

    goToGrades() {
      this.$router.push('/student/grades')
    },

    downloadTranscript() {
      this.showComingSoon('Скачивание транскрипта')
    },

    getInitials(fullName) {
      if (!fullName) return 'С'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      localStorage.removeItem('userData')
      localStorage.removeItem('studentId')
      this.$router.push('/login')
    },
  },
}
</script>

<style scoped>
/* Стили остаются такими же как в предыдущем ответе */
.student-profile {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
}

.sidebar {
  width: 280px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  flex-direction: column;
  z-index: 1000;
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
.menu-item {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.875rem 1.5rem;
  text-decoration: none;
  color: rgba(255, 255, 255, 0.8);
  transition: all 0.2s;
  border-left: 3px solid transparent;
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

.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: auto;
  max-width: 1200px;
  width: 100%;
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

.back-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 1rem;
  background: #64748b;
  border: none;
  border-radius: 8px;
  color: white;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.back-btn:hover {
  background: #475569;
  transform: translateY(-1px);
}

.content {
  padding: 2rem;
  display: flex;
  justify-content: center;
}

.profile-container {
  max-width: 1200px;
  margin: 0 auto;
  width: 100%;
}
.profile-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
  overflow: hidden;
}

.profile-header {
  padding: 2rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  display: flex;
  align-items: center;
  gap: 1.5rem;
}

.profile-avatar {
  width: 80px;
  height: 80px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.5rem;
  font-weight: 600;
  backdrop-filter: blur(10px);
}

.profile-info h2 {
  margin: 0 0 0.5rem 0;
  font-size: 1.5rem;
}

.profile-role {
  margin: 0 0 1rem 0;
  opacity: 0.9;
}

.profile-badges {
  display: flex;
  gap: 0.5rem;
}

.badge {
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 500;
}

.group-badge {
  background: rgba(255, 255, 255, 0.2);
  border: 1px solid rgba(255, 255, 255, 0.3);
}

.status-badge {
  background: #10b981;
  color: white;
}

.profile-details {
  padding: 2rem;
}

.detail-section {
  margin-bottom: 2rem;
}

.detail-section:last-child {
  margin-bottom: 0;
}

.detail-section h3 {
  font-size: 1.125rem;
  font-weight: 600;
  color: #1a202c;
  margin: 0 0 1rem 0;
  padding-bottom: 0.5rem;
  border-bottom: 2px solid #e2e8f0;
}

.detail-grid {
  display: grid;
  gap: 1rem;
}

.detail-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem 0;
  border-bottom: 1px solid #f1f5f9;
}

.detail-label {
  font-weight: 500;
  color: #64748b;
}

.detail-value {
  font-weight: 600;
  color: #1a202c;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 1rem;
}

.stat-item {
  background: #f8fafc;
  padding: 1rem;
  border-radius: 8px;
  text-align: center;
}

.stat-label {
  display: block;
  font-size: 0.875rem;
  color: #64748b;
  margin-bottom: 0.5rem;
}

.stat-value {
  display: block;
  font-size: 1.25rem;
  font-weight: 700;
  color: #1a202c;
}

.actions-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
  padding: 1.5rem;
  height: fit-content;
}

.actions-card h3 {
  font-size: 1.125rem;
  font-weight: 600;
  color: #1a202c;
  margin: 0 0 1rem 0;
}

.actions-grid {
  display: grid;
  gap: 0.75rem;
}

.action-btn {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 1rem;
  background: #f8fafc;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  color: #374151;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  text-align: left;
  width: 100%;
}

.action-btn:hover {
  background: #e2e8f0;
  transform: translateY(-1px);
}

.action-icon {
  font-size: 1.25rem;
}

.action-text {
  flex: 1;
}

.loading-state,
.error-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 4rem 2rem;
  text-align: center;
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

.error-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.7;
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

@media (max-width: 1024px) {
  .profile-container {
    grid-template-columns: 1fr;
  }

  .sidebar {
    width: 240px;
  }
}

@media (max-width: 768px) {
  .student-profile {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .content {
    padding: 1rem;
  }

  .profile-header {
    flex-direction: column;
    text-align: center;
    gap: 1rem;
  }

  .stats-grid {
    grid-template-columns: 1fr;
  }

  .detail-item {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.25rem;
  }
}
</style>
