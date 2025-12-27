<template>
  <div class="teacher-profile">
    <!-- Боковое меню -->
    <nav class="sidebar">
      <div class="sidebar-header">
        <div class="logo">
          <span class="logo-icon">
            <img src="@/icons/icons8-учитель-48.png" class="icon-png" />
          </span>
        </div>
        <h2>Панель преподавателя</h2>
      </div>

      <ul class="sidebar-menu">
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
            <span class="menu-text">Мой журнал</span>
          </a>
        </li>
        <li>
          <a href="#" class="menu-item" @click.prevent="goToGroups">
            <span class="menu-icon">
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Главная"
                class="icon-img"
              />
            </span>
            <span class="menu-text">Мои группы</span>
          </a>
        </li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">
            {{ getInitials(teacherFullName) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ teacherFullName || `ID: ${teacherId}` }}</span>
            <span class="user-role">Преподаватель</span>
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
          <h1>{{ teacherFullName || 'ID преподавателя' }}</h1>
          <p class="welcome-text">Личная информация и данные</p>
        </div>
      </header>

      <div class="content" v-if="!loading">
        <div class="profile-container">
          <!-- Блок с основной информацией -->
          <div class="profile-card">
            <div class="profile-header">
              <div class="profile-avatar">
                {{ getInitials(teacherFullName) }}
              </div>
              <div class="profile-info">
                <h2>{{ teacherFullName || 'Преподаватель' }}</h2>
                <p class="profile-role">Преподаватель</p>
                <div class="profile-badges">
                  <span class="badge status-badge">Активный</span>
                </div>
              </div>
            </div>

            <div class="profile-details">
              <div class="detail-section">
                <h3>Основная информация</h3>
                <div class="detail-grid">
                  <div class="detail-item">
                    <span class="detail-label">ФИО:</span>
                    <span class="detail-value">{{ teacherFullName || 'Не указано' }}</span>
                  </div>
                  <div class="detail-item">
                    <span class="detail-label">Роль:</span>
                    <span class="detail-value">Преподаватель</span>
                  </div>
                  <div class="detail-item">
                    <span class="detail-label">Статус:</span>
                    <span class="detail-value active">Активный</span>
                  </div>
                  <div class="detail-item">
                    <span class="detail-label">Доступ:</span>
                    <span class="detail-value">Полный</span>
                  </div>
                </div>
              </div>

              <div class="detail-section" v-if="academicStats">
                <h3>Академическая статистика</h3>
                <div class="stats-grid">
                  <div class="stat-item">
                    <span class="stat-label">Преподаваемых предметов</span>
                    <span class="stat-value">{{ academicStats.subjectsCount || '0' }}</span>
                    <span class="stat-subtitle">в текущем семестре</span>
                  </div>
                  <div class="stat-item">
                    <span class="stat-label">Количество групп</span>
                    <span class="stat-value">{{ academicStats.groupsCount || '0' }}</span>
                    <span class="stat-subtitle">группы</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Сообщения о загрузке -->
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
  name: 'TeacherProfile',

  data() {
    return {
      loading: true,
      teacherId: '',
      teacherFullName: '',
      academicStats: null,
    }
  },

  async mounted() {
    console.log(' TeacherProfile mounted')

    // Проверяем аутентификацию
    const token = localStorage.getItem('authToken')
    const userRole = localStorage.getItem('userRole')

    console.log(' Auth check:', { token: !!token, userRole })

    if (!token || userRole !== 'teacher') {
      console.log(' Пользователь не авторизован как преподаватель')
      this.$router.push('/login')
      return
    }

    await this.loadProfileData()
  },

  methods: {
    async loadProfileData() {
      try {
        this.loading = true
        this.teacherId = ''
        this.teacherFullName = ''
        this.academicStats = null

        const teacherId = localStorage.getItem('teacherId')
        console.log(' Загружаем профиль для ID преподавателя:', teacherId)

        if (!teacherId || teacherId === 'undefined' || teacherId === 'null') {
          console.log(' ID преподавателя не найден в localStorage')
          this.teacherId = 'ID не найден'
          this.teacherFullName = 'Преподаватель'
          this.academicStats = {
            subjectsCount: '4',
            groupsCount: '3',
            averageGrade: '4.2',
          }
          return
        }

        this.teacherId = teacherId

        // Получаем данные преподавателя из localStorage (они сохраняются при логине)
        const userData = localStorage.getItem('userData')
        const userFullName = localStorage.getItem('userFullName')

        if (userData) {
          try {
            const teacherData = JSON.parse(userData)
            console.log(' Данные преподавателя из localStorage:', teacherData)

            // Получаем ФИО преподавателя
            this.teacherFullName =
              teacherData.fullName ||
              (teacherData.lastName && teacherData.firstName && teacherData.middleName
                ? `${teacherData.lastName} ${teacherData.firstName} ${teacherData.middleName}`
                : teacherData.lastName && teacherData.firstName
                  ? `${teacherData.lastName} ${teacherData.firstName}`
                  : teacherData.name || userFullName || 'Преподаватель')
          } catch (parseError) {
            console.error(' Ошибка парсинга userData:', parseError)
            this.teacherFullName = userFullName || 'Преподаватель'
          }
        } else if (userFullName) {
          this.teacherFullName = userFullName
        }

        // Пробуем загрузить статистику
        await this.loadRealAcademicStats(teacherId)
      } catch (error) {
        console.error(' Ошибка загрузки профиля преподавателя:', error)

        // Показываем демо-данные при ошибке
        this.teacherId = localStorage.getItem('teacherId') || 'ID не найден'
        this.teacherFullName = localStorage.getItem('userFullName') || 'Преподаватель'
        this.academicStats = {
          subjectsCount: '4',
          groupsCount: '3',
          averageGrade: '4.2',
        }
      } finally {
        this.loading = false
        console.log(' Загрузка завершена, loading:', this.loading)
      }
    },

    async loadRealAcademicStats(teacherId) {
      try {
        console.log(' Загружаем реальную статистику преподавателя ID:', teacherId)

        // 1. Загружаем предметы преподавателя
        const subjectsResponse = await api.get(`/api/TeacherSubjects/by-teacher/${teacherId}`)
        const subjects = subjectsResponse.data || []

        // 2. Получаем уникальные группы преподавателя
        const uniqueGroups = new Set()

        // Для каждого предмета получаем его группы
        for (const subjectItem of subjects) {
          const subjectId = subjectItem.subjectId || subjectItem.id
          try {
            // Используем endpoint для получения группы по предмету
            const groupResponse = await api.get(`/api/Subjects/group-by-subject/${subjectId}`)
            if (groupResponse.data) {
              // Ключевое исправление: используем iD_group вместо ID_group
              const groupId = groupResponse.data.iD_group
              if (groupId) {
                uniqueGroups.add(groupId.toString())
              }
            }
          } catch (error) {
            console.warn(` Не удалось получить группу для предмета ${subjectId}:`, error.message)
          }
        }

        // 3. Формируем статистику
        this.academicStats = {
          subjectsCount: subjects.length,
          groupsCount: uniqueGroups.size,
        }

        console.log(' Реальная статистика:', {
          subjects: subjects.length,
          groups: uniqueGroups.size,
          groupIds: Array.from(uniqueGroups),
        })
      } catch (error) {
        console.error(' Ошибка загрузки реальной статистики:', error)

        // Если API не работает, показываем демо-данные на основе информации из localStorage
        const teacherDataStr = localStorage.getItem('userData')
        let demoSubjects = 0
        let demoGroups = 0

        try {
          if (teacherDataStr) {
            const teacherData = JSON.parse(teacherDataStr)
            // Если есть информация о предметах в данных пользователя
            if (teacherData.subjects && Array.isArray(teacherData.subjects)) {
              demoSubjects = teacherData.subjects.length
            }
          }
        } catch (e) {
          console.error('Ошибка парсинга teacherData:', e)
        }

        this.academicStats = {
          subjectsCount: demoSubjects || '0',
          groupsCount: demoGroups || '0',
        }
      }
    },

    getInitials(fullName) {
      if (!fullName) return 'П'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
    },

    goToGrades() {
      this.$router.push('/teacher/grades')
    },

    goToGroups() {
      this.$router.push('/teacher/groups')
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      localStorage.removeItem('userData')
      localStorage.removeItem('teacherId')
      localStorage.removeItem('userFullName')
      this.$router.push('/login')
    },
  },
}
</script>

<style scoped>
/* Стили полностью такие же как у студента */
.teacher-profile {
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

.user-role {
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

.id-badge {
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

.detail-value.active {
  color: #10b981;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr); /* Было 3, стало 2 */
  gap: 1rem;
  max-width: 600px; /* Ограничиваем ширину */
  margin: 0 auto; /* Центрируем блок */
}

.stat-item {
  background: #f8fafc;
  padding: 1.5rem;
  border-radius: 8px;
  text-align: center;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.stat-label {
  display: block;
  font-size: 0.875rem;
  color: #64748b;
  margin-bottom: 0.5rem;
}

.stat-value {
  display: block;
  font-size: 1.5rem;
  font-weight: 700;
  color: #1a202c;
  margin-bottom: 0.25rem;
}

.stat-subtitle {
  display: block;
  font-size: 0.75rem;
  color: #94a3b8;
}

.loading-state {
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

@media (max-width: 1024px) {
  .sidebar {
    width: 240px;
  }

  .stats-grid {
    grid-template-columns: repeat(2, 1fr);
  }
}

@media (max-width: 768px) {
  .teacher-profile {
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

  .sidebar-menu {
    display: flex;
    justify-content: space-around;
    padding: 1rem 0;
  }

  .sidebar-menu li {
    flex: 1;
    text-align: center;
  }

  .menu-item {
    flex-direction: column;
    gap: 0.5rem;
    padding: 0.5rem;
    font-size: 0.875rem;
  }

  .menu-icon {
    font-size: 1.25rem;
  }
}
</style>
