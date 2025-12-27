<template>
  <div class="app-container">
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
          <a href="#" class="menu-item" @click.prevent="goToGrades">
            <span class="menu-icon">
              <img src="@/icons/icons8-результаты-теста-30.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мои оценки</span>
          </a>
        </li>
        <li>
          <a href="#" class="menu-item active" @click.prevent>
            <span class="menu-icon">
              <img src="@/icons/icons8-кубок-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Рейтинг группы</span>
          </a>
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
      <div class="content-wrapper">
        <!-- Хлебные крошки или заголовок -->
        <div class="page-header">
          <h1>Рейтинг группы</h1>
          <p v-if="groupName">{{ groupName }}</p>
          <div class="header-stats" v-if="studentData.rank">
            <span class="current-rank">
              Ваше место: {{ studentData.rank }} из
              {{ studentData.totalInGroup || groupRating.length }}
            </span>
          </div>
        </div>

        <!-- Информация о текущем студенте -->
        <div class="current-student-card" v-if="currentStudent">
          <div class="avatar-circle">
            <span class="avatar-text">{{ currentStudent.initials }}</span>
          </div>
          <div class="student-info">
            <h3>{{ currentStudent.fullName }}</h3>
            <div class="student-stats">
              <div class="stat">
                <span class="stat-label">Место в рейтинге:</span>
                <span class="stat-value rank-badge">{{ studentData.rank }}</span>
              </div>
              <div class="stat">
                <span class="stat-label">Средний балл:</span>
                <span class="stat-value grade">{{ currentStudent.averageGrade.toFixed(2) }}</span>
              </div>
              <div class="stat">
                <span class="stat-label">Успеваемость:</span>
                <span class="stat-value">{{ currentStudent.performance }}%</span>
              </div>
            </div>
          </div>
        </div>

        <!-- Таблица рейтинга -->
        <div class="rating-table-container">
          <div class="table-header">
            <h2>Полный рейтинг группы</h2>
            <div class="table-info">
              Всего студентов: {{ groupRating.length }}
              <span v-if="isDemoData" class="demo-badge">Демо-данные</span>
            </div>
          </div>

          <div class="rating-table">
            <!-- Заголовок таблицы -->
            <div class="table-row header">
              <div class="cell rank">Место</div>
              <div class="cell student">Студент</div>
              <div class="cell grade">Средний балл</div>
              <div class="cell performance">Успеваемость</div>
              <div class="cell status">Статус</div>
            </div>

            <!-- Строки с данными студентов -->
            <div
              v-for="student in groupRating"
              :key="student.id"
              :class="[
                'table-row',
                {
                  'current-student': student.isCurrent,
                  'demo-data': student.isDemoGrades,
                },
              ]"
            >
              <div class="cell rank">
                <span
                  class="rank-number"
                  :class="{
                    'rank-1': student.rank === 1,
                    'rank-2': student.rank === 2,
                    'rank-3': student.rank === 3,
                  }"
                >
                  {{ student.rank }}
                </span>
              </div>
              <div class="cell student">
                <div class="student-avatar">
                  <span class="avatar-small">{{ student.initials }}</span>
                </div>
                <div class="student-name">
                  {{ student.fullName }}
                  <span v-if="student.isCurrent" class="you-badge">Вы</span>
                </div>
              </div>
              <div class="cell grade">
                <span class="grade-value">{{ student.averageGrade.toFixed(2) }}</span>
                <span class="grade-max">/5.00</span>
              </div>
              <div class="cell performance">
                <div class="progress-container">
                  <div
                    class="progress-bar"
                    :style="{ width: student.performance + '%' }"
                    :class="{
                      'progress-excellent': student.performance >= 80,
                      'progress-good': student.performance >= 60 && student.performance < 80,
                      'progress-average': student.performance >= 40 && student.performance < 60,
                      'progress-poor': student.performance < 40,
                    }"
                  ></div>
                  <span class="progress-text">{{ student.performance }}%</span>
                </div>
              </div>
              <div class="cell status">
                <span v-if="student.isCurrent" class="status-badge current">Текущий</span>
                <span v-else-if="student.isDemoGrades" class="status-badge demo">Демо</span>
                <span v-else class="status-badge">Активный</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </main>
  </div>
</template>

<script>
import api from '@/services/api'
export default {
  name: 'GroupRating',
  data() {
    return {
      groupRating: [],
      studentData: {
        rank: 0,
        totalInGroup: 0,
      },
      currentStudent: null,
      groupName: '',
      facultyName: '',
      totalStudents: 0,
      isDemoData: false,
      isLoading: true,
      studentProfile: {
        fullName: '',
        groupName: '',
      },
    }
  },
  created() {
    this.loadStudentProfile()
    this.loadGroupRating()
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

    async loadGroupRating() {
      try {
        console.log(' Загружаем рейтинг группы...')

        const currentStudentId = parseInt(localStorage.getItem('studentId'))

        if (!currentStudentId) {
          throw new Error('ID студента не найден в localStorage')
        }

        console.log(` Текущий ID студента: ${currentStudentId}`)

        // Показываем индикатор загрузки
        this.isLoading = true

        // Сначала создаем демо-рейтинг для мгновенного отображения

        // Затем пытаемся загрузить реальные данные
        await this.tryLoadRealGroupRating(currentStudentId)

        // Обновляем флаг демо-данных
        this.isDemoData = this.groupRating.some((student) => student.isDemoGrades)

        // Находим текущего студента
        this.currentStudent = this.groupRating.find((student) => student.isCurrent)
      } catch (error) {
        console.error(' Ошибка в loadGroupRating:', error)
        // Демо-рейтинг уже создан, ошибка не критична
      } finally {
        this.isLoading = false
      }
    },

    getInitials(fullName) {
      if (!fullName) return 'Н/Д'

      const parts = fullName.split(' ').filter((part) => part.length > 0)

      if (parts.length >= 3) {
        return `${parts[0][0]}${parts[1][0]}${parts[2][0]}`.toUpperCase()
      } else if (parts.length === 2) {
        return `${parts[0][0]}${parts[1][0]}`.toUpperCase()
      } else if (parts.length === 1 && parts[0].length >= 3) {
        return parts[0].substring(0, 3).toUpperCase()
      }

      return 'Н/Д'
    },

    async tryLoadRealGroupRating(currentStudentId) {
      try {
        console.log(' Загружаем реальный рейтинг группы...')

        // ПРАВИЛЬНЫЙ ЭНДПОИНТ
        const correctEndpoint = `/api/Groups/${currentStudentId}/group-rating`
        const url = `https://localhost:7049${correctEndpoint}`

        console.log(` Используем правильный URL: ${url}`)

        const response = await fetch(url, {
          method: 'GET',
          headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json',
          },
        })

        console.log(` Ответ от API:`, {
          status: response.status,
          statusText: response.statusText,
          ok: response.ok,
          url: url,
        })

        if (response.ok) {
          const ratingData = await response.json()
          console.log(' Данные получены успешно!', ratingData)
          this.updateRatingWithRealData(ratingData, currentStudentId)
          return
        }

        // Если ошибка 404 или другая
        console.log(` API вернул ошибку ${response.status}`)

        // Пробуем прочитать тело ошибки
        try {
          const errorText = await response.text()
          console.log(' Тело ошибки:', errorText)
          // eslint-disable-next-line no-unused-vars
        } catch (e) {
          console.log('Не удалось прочитать тело ошибки')
        }

        // Пробуем альтернативные варианты (на случай если эндпоинт немного отличается)
        await this.tryAlternativeEndpoints(currentStudentId)
      } catch (error) {
        console.log(' Сетевая ошибка при загрузке рейтинга:', error.message)

        // Если API недоступно, пытаемся получить данные через старый метод
        await this.tryLoadGroupDataManually(currentStudentId)
      }
    },

    async tryAlternativeEndpoints(currentStudentId) {
      try {
        console.log(' Пробуем альтернативные варианты эндпоинта...')

        const baseUrl = 'https://localhost:7049'

        // Разные возможные варианты (с учетом вашего эндпоинта)
        const alternativeEndpoints = [
          `/api/Groups/group-rating/${currentStudentId}`,
          `/api/Groups/GroupRating/${currentStudentId}`,
          `/api/Students/${currentStudentId}/group-rating`,
          `/api/Students/group-rating/${currentStudentId}`,
        ]

        for (const endpoint of alternativeEndpoints) {
          const url = `${baseUrl}${endpoint}`
          console.log(` Пробуем: ${endpoint}`)

          try {
            const response = await fetch(url)
            console.log(`  Статус: ${response.status} ${response.ok ? '✅' : '❌'}`)

            if (response.ok) {
              const data = await response.json()
              console.log(` Найден рабочий эндпоинт: ${endpoint}`)
              this.updateRatingWithRealData(data, currentStudentId)
              return
            }
          } catch (error) {
            console.log(`  Ошибка: ${error.message}`)
          }
        }

        console.log(' Ни один из альтернативных эндпоинтов не сработал')
      } catch (error) {
        console.log(' Ошибка при проверке альтернативных эндпоинтов:', error.message)
      }
    },

    updateRatingWithRealData(ratingData, currentStudentId) {
      console.log(' Обновляем рейтинг реальными данными...')

      // Проверяем структуру данных
      if (!ratingData) {
        console.warn(' Данные рейтинга пусты')
        return
      }

      // Вариант 1: если данные содержат список ratings
      if (ratingData.ratings && Array.isArray(ratingData.ratings)) {
        const rankedStudents = ratingData.ratings.map((item) => {
          const studentId = item.studentId || item.id || item.ID_student

          return {
            id: studentId,
            fullName: item.fullName || 'Неизвестный студент',
            averageGrade: item.averageGrade || 0,
            performance: Math.round(((item.averageGrade || 0) / 5) * 100),
            isCurrent: studentId === currentStudentId,
            hasRealData: true,
            isDemoGrades: false,
            rank: item.position || item.rank || 0,
            totalGrades: item.totalGrades || 0,
            initials: item.initials || this.getInitials(item.fullName), // Исправлено на getInitials
            groupName: item.groupName || ratingData.groupName || 'Не указана',
          }
        })

        // Сортируем по позиции в рейтинге, если не отсортировано
        const sortedStudents = rankedStudents.sort((a, b) => a.rank - b.rank)

        this.groupRating = sortedStudents

        // Обновляем данные текущего студента
        const currentStudent = sortedStudents.find((s) => s.isCurrent)
        if (currentStudent) {
          this.studentData.rank = currentStudent.rank
          this.studentData.totalInGroup = sortedStudents.length
          console.log(
            ` Текущий студент на ${currentStudent.rank} месте из ${sortedStudents.length}`,
          )
        }

        // Если есть общая информация о группе
        if (ratingData.groupName) {
          this.groupName = ratingData.groupName
        }
        if (ratingData.facultyName) {
          this.facultyName = ratingData.facultyName
        }
        if (ratingData.totalStudents) {
          this.totalStudents = ratingData.totalStudents
        }

        console.log(' Рейтинг обновлен реальными данными из API')
        return
      }

      // Вариант 2: если данные - это просто массив
      if (Array.isArray(ratingData)) {
        const rankedStudents = ratingData.map((item, index) => {
          const studentId = item.studentId || item.id || item.ID_student

          return {
            id: studentId,
            fullName: item.fullName || 'Неизвестный студент',
            averageGrade: item.averageGrade || 0,
            performance: Math.round(((item.averageGrade || 0) / 5) * 100),
            isCurrent: studentId === currentStudentId,
            hasRealData: true,
            isDemoGrades: false,
            rank: item.position || index + 1,
            totalGrades: item.totalGrades || 0,
            initials: item.initials || this.getInitials(item.fullName), // Исправлено на getInitials
          }
        })

        this.groupRating = rankedStudents

        // Обновляем данные текущего студента
        const currentStudent = rankedStudents.find((s) => s.isCurrent)
        if (currentStudent) {
          this.studentData.rank = currentStudent.rank
          this.studentData.totalInGroup = rankedStudents.length
          console.log(
            ` Текущий студент на ${currentStudent.rank} месте из ${rankedStudents.length}`,
          )
        }

        console.log(' Рейтинг обновлен реальными данными из API')
        return
      }

      // Вариант 3: если данные содержат студентов в другом формате
      if (ratingData.students && Array.isArray(ratingData.students)) {
        console.log(' Данные содержат список студентов в поле "students"')
        // Рекурсивно вызываем с правильными данными
        this.updateRatingWithRealData(ratingData.students, currentStudentId)
        return
      }

      console.warn(' Неизвестный формат данных:', ratingData)

      // Сохраняем для отладки
      localStorage.setItem(
        'debugRatingData',
        JSON.stringify({
          data: ratingData,
          studentId: currentStudentId,
          timestamp: new Date().toISOString(),
        }),
      )
    },

    async tryLoadGroupDataManually(currentStudentId) {
      try {
        console.log(' Пытаемся получить данные вручную...')

        // 1. Получаем данные текущего студента
        const currentStudentResponse = await fetch(
          `https://localhost:7049/api/Students/${currentStudentId}`,
        )
        if (!currentStudentResponse.ok) {
          console.log(' Не удалось загрузить данные студента')
          return
        }

        const currentStudent = await currentStudentResponse.json()

        // 2. Определяем ID группы
        const groupId = currentStudent.groupId || currentStudent.groupID || currentStudent.ID_group

        if (!groupId) {
          console.log(' У студента не указана группа')
          return
        }

        console.log(` ID группы студента: ${groupId}`)

        // 3. Получаем всех студентов этой группы
        const groupStudentsResponse = await fetch(
          `https://localhost:7049/api/Students/by-group/${groupId}`,
        )
        if (!groupStudentsResponse.ok) {
          console.log(' Не удалось загрузить студентов группы')
          return
        }

        const groupStudents = await groupStudentsResponse.json()

        console.log(` Найдено студентов в группе: ${groupStudents.length}`)

        if (groupStudents.length > 0) {
          // 4. Для каждого студента получаем оценки и рассчитываем средний балл
          const studentsWithStats = []

          for (const student of groupStudents) {
            const studentId = student.iD_student || student.id || student.ID_student

            try {
              // Получаем оценки студента
              const gradesResponse = await fetch(
                `https://localhost:7049/api/Grades/by-student/${studentId}`,
              )
              if (gradesResponse.ok) {
                const grades = await gradesResponse.json()

                let averageGrade = 0
                if (grades && grades.length > 0) {
                  const sum = grades.reduce(
                    (total, grade) => total + (grade.gradeValue || grade.score || 0),
                    0,
                  )
                  averageGrade = sum / grades.length
                }

                studentsWithStats.push({
                  id: studentId,
                  fullName:
                    student.fullName ||
                    `${student.lastName || ''} ${student.firstName || ''}`.trim(),
                  averageGrade: parseFloat(averageGrade.toFixed(2)),
                  performance: Math.round((averageGrade / 5) * 100),
                  isCurrent: studentId === currentStudentId,
                  hasRealData: true,
                  isDemoGrades: false,
                  totalGrades: grades ? grades.length : 0,
                })
              }
            } catch (error) {
              console.log(` Не удалось получить оценки для студента ${studentId}:`, error.message)
            }
          }

          // Сортируем по среднему баллу
          const rankedStudents = studentsWithStats
            .sort((a, b) => b.averageGrade - a.averageGrade)
            .map((student, index) => ({
              ...student,
              rank: index + 1,
              initials: this.getInitials(student.fullName), // Исправлено на getInitials
            }))

          // Обновляем рейтинг
          this.groupRating = rankedStudents

          // Обновляем ранг текущего студента
          const currentStudentRank = rankedStudents.find((s) => s.isCurrent)?.rank || 0
          this.studentData.rank = currentStudentRank
          this.studentData.totalInGroup = rankedStudents.length

          console.log(' Рейтинг обновлен данными, полученными вручную')
          console.log(`Текущий студент на ${currentStudentRank} месте из ${rankedStudents.length}`)
        }
      } catch (error) {
        console.log(' Ошибка при ручном получении данных:', error.message)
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

    goToGrades() {
      this.$router.push('/student/grades')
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
.app-container {
  display: flex;
  min-height: 100vh;
  background-color: #f8fafc;
}
/* Стили бокового меню */
/* Боковое меню */
.sidebar {
  width: 280px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  flex-direction: column;
  position: fixed;
  top: 0;
  left: 0;
  bottom: 0;
  z-index: 100;
  box-shadow: 2px 0 10px rgba(0, 0, 0, 0.1);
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
  overflow-y: auto;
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
}

.user-details {
  flex: 1;
}

.user-name {
  display: block;
  font-weight: 600;
  color: white;
  font-size: 0.875rem;
  margin-bottom: 0.25rem;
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
}

.logout-btn:hover {
  background: rgba(255, 255, 255, 0.2);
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
.main-content {
  flex: 1;
  margin-left: 280px; /* Ширина бокового меню */
  padding: 24px;
  min-height: 100vh;
}
.content-wrapper {
  max-width: 1200px;
  margin: 0 auto;
}
.page-header {
  margin-bottom: 32px;
}

.page-header h1 {
  font-size: 28px;
  font-weight: 600;
  color: #1a1a1a;
  margin-bottom: 8px;
}

.page-header p {
  color: #666;
  font-size: 16px;
  margin-bottom: 16px;
}

.header-stats {
  background: #f0f7ff;
  padding: 12px 20px;
  border-radius: 8px;
  display: inline-block;
}

.current-rank {
  font-size: 16px;
  font-weight: 500;
  color: #0066cc;
}

.current-student-card {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 12px;
  padding: 24px;
  margin-bottom: 32px;
  color: white;
  display: flex;
  align-items: center;
  gap: 24px;
}

.avatar-circle {
  width: 80px;
  height: 80px;
  background: rgba(255, 255, 255, 0.2);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 24px;
  font-weight: 600;
}

.student-info h3 {
  margin: 0 0 12px 0;
  font-size: 24px;
  font-weight: 600;
}

.student-stats {
  display: flex;
  gap: 32px;
  flex-wrap: wrap;
}

.stat {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.stat-label {
  font-size: 14px;
  opacity: 0.9;
}

.stat-value {
  font-size: 20px;
  font-weight: 600;
}

.rank-badge {
  background: white;
  color: #667eea;
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 18px;
}

.grade {
  font-size: 24px;
}

.rating-table-container {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  overflow: hidden;
}

.table-header {
  padding: 20px 24px;
  border-bottom: 1px solid #eaeaea;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.table-header h2 {
  margin: 0;
  font-size: 20px;
  font-weight: 600;
  color: #1a1a1a;
}

.table-info {
  color: #666;
  font-size: 14px;
}

.demo-badge {
  background: #ffd700;
  color: #333;
  padding: 4px 8px;
  border-radius: 4px;
  margin-left: 8px;
  font-size: 12px;
  font-weight: 500;
}

.rating-table {
  display: flex;
  flex-direction: column;
}

.table-row {
  display: grid;
  grid-template-columns: 80px 1fr 120px 180px 120px;
  align-items: center;
  padding: 16px 24px;
  border-bottom: 1px solid #f5f5f5;
  transition: background-color 0.2s;
}

.table-row.header {
  background: #f9f9f9;
  font-weight: 600;
  color: #666;
  border-bottom: 2px solid #eaeaea;
}

.table-row.current-student {
  background: #f0f7ff;
  position: relative;
}

.table-row.current-student::before {
  content: '';
  position: absolute;
  left: 0;
  top: 0;
  bottom: 0;
  width: 4px;
  background: #0066cc;
}

.table-row.demo-data {
  opacity: 0.7;
}

.table-row:hover:not(.header) {
  background: #fafafa;
}

.cell {
  padding: 0 8px;
}

.cell.rank {
  text-align: center;
}

.rank-number {
  display: inline-block;
  width: 36px;
  height: 36px;
  line-height: 36px;
  border-radius: 50%;
  font-weight: 600;
  text-align: center;
}

.rank-1 {
  background: linear-gradient(135deg, #ffd700, #ffa500);
  color: #333;
}

.rank-2 {
  background: linear-gradient(135deg, #c0c0c0, #a9a9a9);
  color: white;
}

.rank-3 {
  background: linear-gradient(135deg, #cd7f32, #a0522d);
  color: white;
}

.cell.student {
  display: flex;
  align-items: center;
  gap: 12px;
}

.student-avatar {
  width: 36px;
  height: 36px;
  background: #eaeaea;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  font-weight: 600;
  color: #666;
}

.student-name {
  flex: 1;
  display: flex;
  align-items: center;
  gap: 8px;
}

.you-badge {
  background: #0066cc;
  color: white;
  padding: 2px 8px;
  border-radius: 10px;
  font-size: 12px;
  font-weight: 500;
}

.grade-value {
  font-size: 18px;
  font-weight: 600;
  color: #1a1a1a;
}

.grade-max {
  color: #999;
  font-size: 14px;
}

.progress-container {
  position: relative;
  height: 24px;
  background: #f0f0f0;
  border-radius: 12px;
  overflow: hidden;
}

.progress-bar {
  height: 100%;
  border-radius: 12px;
  transition: width 0.3s ease;
}

.progress-excellent {
  background: linear-gradient(90deg, #10b981, #34d399);
}

.progress-good {
  background: linear-gradient(90deg, #3b82f6, #60a5fa);
}

.progress-average {
  background: linear-gradient(90deg, #f59e0b, #fbbf24);
}

.progress-poor {
  background: linear-gradient(90deg, #ef4444, #f87171);
}

.progress-text {
  position: absolute;
  left: 10px;
  top: 50%;
  transform: translateY(-50%);
  font-size: 12px;
  font-weight: 600;
  color: white;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.2);
}

.status-badge {
  display: inline-block;
  padding: 6px 12px;
  border-radius: 6px;
  font-size: 12px;
  font-weight: 500;
}

.status-badge.current {
  background: #dbeafe;
  color: #1e40af;
}

.status-badge.demo {
  background: #fef3c7;
  color: #92400e;
}

.demo-notice {
  background: #fffbeb;
  border-top: 1px solid #fef3c7;
  padding: 16px 24px;
  text-align: center;
  color: #92400e;
  font-size: 14px;
}

.loading-spinner {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 300px;
}

.empty-state {
  text-align: center;
  padding: 48px;
  color: #666;
}

.empty-state img {
  max-width: 200px;
  margin-bottom: 24px;
}
</style>
