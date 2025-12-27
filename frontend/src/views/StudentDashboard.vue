<template>
  <div class="student-dashboard">
    <!-- Боковое меню -->
    <nav class="sidebar">
      <div class="sidebar-header">
        <div class="logo">
          <span class="logo-icon">
            <img src="@/icons/icons8-graduation-cap-48.png" class="icon-png" />
          </span>
        </div>
        <h2>Cтраница студента</h2>
      </div>

      <ul class="sidebar-menu">
        <li>
          <a href="#" class="menu-item active" @click.prevent>
            <span class="menu-icon">
              <img src="@/icons/icons8-главная-страница-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Главная</span>
          </a>
        </li>
        <li>
          <a href="#" class="menu-item" @click.prevent="showProfile">
            <span class="menu-icon">
              <img src="@/icons/icons8-гость-мужчина-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мой профиль</span>
          </a>
        </li>
        <li>
          <a href="#" class="menu-item" @click.prevent="showGrades">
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

        <li></li>
        <li></li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">
            {{ getInitials(studentData.profile?.fullName) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ studentData.profile?.fullName || 'Студент' }}</span>
            <span class="user-group">{{ studentData.profile?.groupName || 'Группа' }}</span>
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
          <h1>Главная</h1>
          <p class="welcome-text">
            Добро пожаловать, {{ studentData.profile?.fullName || 'Студент' }}!
          </p>
        </div>
      </header>

      <div class="content" v-if="!loading && studentData.profile">
        <!-- Статистика -->
        <div class="stats-grid">
          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon grade">
                <img src="@/icons/icons8-результаты-теста-30.png" class="icon-png" />
              </div>
              <div class="stat-trend" v-if="studentData.averageGrade >= 4.5">↑</div>
            </div>
            <div class="stat-content">
              <h3>Средний балл</h3>
              <p class="stat-value">{{ studentData.averageGrade || 0 }}</p>
              <p class="stat-label">из 5.0</p>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon rank">
                <img src="@/icons/icons8-кубок-30.png" class="icon-png" />
              </div>
              <div class="stat-trend" v-if="studentData.rank <= 3">★</div>
            </div>
            <div class="stat-content">
              <h3>Место в рейтинге</h3>
              <p class="stat-value">{{ studentData.rank || 0 }}</p>
              <p class="stat-label">из {{ studentData.totalInGroup || 0 }}</p>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon subjects">
                <img src="@/icons/icons8-книги-32.png" class="icon-png" />
              </div>
            </div>
            <div class="stat-content">
              <h3>Предметов</h3>
              <p class="stat-value">{{ studentData.subjectsCount || 0 }}</p>
              <p class="stat-label">в семестре</p>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-header">
              <div class="stat-icon performance">
                <img src="@/icons/icons8-звезда-30.png" class="icon-png" />
              </div>
            </div>
            <div class="stat-content">
              <h3>Успеваемость</h3>
              <p class="stat-value">{{ studentData.performance || 0 }}%</p>
              <p class="stat-label">общая</p>
            </div>
          </div>
        </div>

        <div class="content-grid">
          <!-- Блок с последними оценками -->
          <section class="content-section">
            <div class="section-header">
              <h2>Последние оценки</h2>
              <button class="view-all-btn" @click="showGrades">
                Все оценки
                <span class="arrow">→</span>
              </button>
            </div>
            <div class="grades-card">
              <div class="table-container">
                <table class="grades-table">
                  <thead>
                    <tr>
                      <th>Предмет</th>
                      <th>Преподаватель</th>
                      <th>Оценка</th>
                      <th>Дата</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr v-for="grade in studentData.grades.slice(0, 5)" :key="grade.id_grade">
                      <td>
                        <div class="subject-cell">
                          <span class="subject-icon">
                            <img src="@/icons/icons8-книга-24.png" class="icon-png" />
                          </span>
                          {{ grade.subjectName || 'Не указан' }}
                        </div>
                      </td>
                      <td>{{ grade.teacherName || 'Не назначен' }}</td>
                      <td>
                        <span class="grade-badge" :class="getGradeClass(grade.score)">
                          {{ grade.score || 0 }}
                        </span>
                      </td>
                      <td class="date-cell">{{ formatDate(grade.dateAssigned) }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
              <div v-if="studentData.grades.length === 0" class="no-data">
                <div class="no-data-icon">📝</div>
                <p>Оценки пока отсутствуют</p>
              </div>
            </div>
          </section>

          <!-- Блок с рейтингом группы -->
          <section class="content-section">
            <div class="section-header">
              <h2>Рейтинг группы</h2>
              <div class="section-actions">
                <span class="group-badge">{{ studentData.profile?.groupName }}</span>
                <button @click="loadGroupRating" class="icon-btn" title="Обновить рейтинг">
                  ↻
                </button>
              </div>
            </div>
            <div class="rating-card">
              <div class="rating-list">
                <div
                  v-for="student in groupRating.slice(0, 5)"
                  :key="student.id"
                  class="rating-item"
                  :class="{
                    current: student.isCurrent,
                    'top-1': student.rank === 1,
                    'top-3': student.rank <= 3,
                  }"
                >
                  <div class="rating-rank">
                    <span class="rank-number" :class="getRankClass(student.rank)">
                      {{ student.rank }}
                    </span>
                  </div>
                  <div class="student-avatar" :class="getRankClass(student.rank)">
                    {{ getInitials(student.fullName) }}
                  </div>
                  <div class="student-info">
                    <span class="student-name" :class="{ current: student.isCurrent }">
                      {{ student.fullName }}
                    </span>
                    <span class="student-stats">
                      Средний балл: <strong>{{ student.averageGrade.toFixed(1) }}</strong>
                    </span>
                  </div>
                  <div class="student-performance">
                    <div class="progress-bar">
                      <div
                        class="progress-fill"
                        :style="{ width: student.performance + '%' }"
                        :class="getRankClass(student.rank)"
                      ></div>
                    </div>
                    <span class="performance-text">{{ student.performance }}%</span>
                  </div>
                </div>
              </div>
              <div v-if="groupRating.length === 0" class="no-data">
                <div class="no-data-icon">🏆</div>
                <p>Данные рейтинга недоступны</p>
              </div>
            </div>
          </section>
        </div>
      </div>

      <!-- Сообщения о загрузке и ошибках -->
      <div v-else-if="!loading && error" class="error-state">
        <div class="error-icon">⚠️</div>
        <h3>Ошибка загрузки</h3>
        <p>{{ error }}</p>
        <button @click="loadAllData" class="retry-btn">Повторить попытку</button>
      </div>

      <div v-else class="loading-state">
        <div class="loading-spinner"></div>
        <p>Загрузка данных...</p>
      </div>
    </main>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'StudentDashboard',
  data() {
    return {
      loading: true,
      error: null,
      studentData: {
        profile: null,
        averageGrade: 0,
        rank: 0,
        totalInGroup: 0,
        subjectsCount: 0,
        performance: 0,
        grades: [],
      },
      groupRating: [],
    }
  },

  async mounted() {
    // Проверяем аутентификацию
    const token = localStorage.getItem('authToken')
    const userRole = localStorage.getItem('userRole')

    if (!token || userRole !== 'student') {
      console.log('Пользователь не авторизован как студент')
      this.$router.push('/login')
      return
    }

    await this.loadAllData()
    //await this.loadStudentProfile()
  },

  methods: {
    async loadAllData() {
      try {
        this.loading = true
        this.error = null

        const studentId = localStorage.getItem('studentId')
        console.log(' ID из localStorage:', studentId)

        if (!studentId || studentId === 'undefined' || studentId === 'null') {
          throw new Error('ID студента не найден. Пожалуйста, войдите снова.')
        }

        console.log(' Используем ID:', studentId)
        await this.loadDashboardData(studentId)
        await this.loadGroupRating() // Теперь этот метод работает только с группой
      } catch (error) {
        console.error(' Ошибка загрузки данных:', error)
        this.error = `Ошибка: ${error.message}`

        // Показываем более информативное сообщение
        if (error.message.includes('сеть') || error.message.includes('Network')) {
          this.error = 'Проблемы с подключением к серверу. Проверьте интернет-соединение.'
        }
      } finally {
        this.loading = false
      }
    },
    showProfile() {
      this.$router.push('/student-profile')
    },

    async loadDashboardData(studentId) {
      try {
        console.log(' Загружаем дашборд для ID:', studentId)

        // 1. Профиль студента
        const profileResponse = await api.get(`/api/Students/${studentId}`)
        console.log(' Профиль студента:', profileResponse.data)

        // 2. Оценки студента
        const gradesResponse = await api.get(`/api/Grades/student/${studentId}`)
        console.log(' Оценки студента:', gradesResponse.data)

        if (profileResponse.data) {
          this.studentData.profile = profileResponse.data

          if (gradesResponse.data && Array.isArray(gradesResponse.data)) {
            // 3. Загружаем связи преподавателей и предметов
            const teacherSubjectMap = await this.loadTeacherSubjectMap()

            // 4. Обогащаем оценки с использованием связей
            const enrichedGrades = await this.enrichGradesWithCorrectTeachers(
              gradesResponse.data,
              teacherSubjectMap,
            )

            // 5. Берем последние оценки
            const latestGrades = this.getLatestGrades(enrichedGrades)
            this.studentData.grades = latestGrades

            console.log(' Оценки с правильными преподавателями:', latestGrades)
          } else {
            this.studentData.grades = []
          }

          this.calculateStatistics()
        }
      } catch (error) {
        console.error(' Ошибка дашборда:', error)
        await this.loadDataManually(studentId)
      }
    },

    // Метод для загрузки всех связей преподаватель-предмет
    async loadTeacherSubjectMap() {
      try {
        console.log(' Загружаем связи преподавателей и предметов...')

        // Предполагаем, что у вас есть endpoint для teachers_subjects
        // Если нет, создайте его на бэкенде или используйте raw SQL
        const response = await api.get('/api/TeacherSubjects')

        if (response.data && Array.isArray(response.data)) {
          // Создаем Map: subjectId -> teacherId
          const subjectToTeacherMap = new Map()
          // И обратную Map: teacherId -> [subjectIds]
          const teacherToSubjectsMap = new Map()

          response.data.forEach((item) => {
            const subjectId = item.ID_subject || item.subjectId
            const teacherId = item.ID_teacher || item.teacherId

            if (subjectId && teacherId) {
              subjectToTeacherMap.set(subjectId, teacherId)

              if (!teacherToSubjectsMap.has(teacherId)) {
                teacherToSubjectsMap.set(teacherId, [])
              }
              teacherToSubjectsMap.get(teacherId).push(subjectId)
            }
          })

          console.log(' Загружено связей:', subjectToTeacherMap.size)
          console.log(
            ' Маппинг предмет->преподаватель:',
            Array.from(subjectToTeacherMap.entries()).slice(0, 5),
          )

          return {
            subjectToTeacher: subjectToTeacherMap,
            teacherToSubjects: teacherToSubjectsMap,
            rawData: response.data,
          }
        }

        return { subjectToTeacher: new Map(), teacherToSubjects: new Map(), rawData: [] }
      } catch (error) {
        console.error(' Ошибка загрузки связей преподаватель-предмет:', error)
        return { subjectToTeacher: new Map(), teacherToSubjects: new Map(), rawData: [] }
      }
    },
    async loadDataManually(studentId) {
      console.log('Загружаем данные вручную...')

      try {
        // Пробуем endpoint дашборда
        const dashboardResponse = await api.get(`/api/Students/${studentId}/dashboard`)
        if (dashboardResponse.data) {
          console.log(' Dashboard данные:', dashboardResponse.data)
          this.studentData = dashboardResponse.data

          // Если в данных нет teacherName для оценок, обогащаем их
          if (this.studentData.grades && Array.isArray(this.studentData.grades)) {
            // Обогащаем оценки именами преподавателей
            const enrichedGrades = await this.enrichGradesWithTeachers(this.studentData.grades)
            this.studentData.grades = enrichedGrades
          }
        } else {
          throw new Error('Дашборд вернул пустые данные')
        }
      } catch (dashboardError) {
        console.error(' Dashboard не работает:', dashboardError)

        // Загружаем данные по отдельности
        const profileResponse = await api.get(`/api/Students/${studentId}`)
        if (!profileResponse.data) {
          throw new Error('Не удалось загрузить профиль студента')
        }
        this.studentData.profile = profileResponse.data

        // Загружаем оценки отдельно
        try {
          // Используем endpoint, который возвращает teacherId
          const gradesResponse = await api.get(`/api/Grades/student/${studentId}`)

          // Обогащаем оценки именами преподавателей
          if (gradesResponse.data && Array.isArray(gradesResponse.data)) {
            const enrichedGrades = await this.enrichGradesWithTeachers(gradesResponse.data)
            // Берем только последние оценки по каждому предмету (как на скриншоте)
            this.studentData.grades = this.getLatestGrades(enrichedGrades)
          } else {
            this.studentData.grades = []
          }
        } catch (gradesError) {
          console.error(' Оценки недоступны:', gradesError)
          this.studentData.grades = []
        }

        // Рассчитываем статистику
        this.calculateStatistics()

        console.log(' Данные загружены вручную')
      }
    },

    // Метод для обогащения оценок с использованием связей
    async enrichGradesWithCorrectTeachers(grades, teacherSubjectMap) {
      if (!grades || !Array.isArray(grades) || grades.length === 0) return grades

      try {
        console.log(' Обогащаем оценки правильными преподавателями...')

        // 1. Сначала посмотрим, какие связи вообще есть
        console.log(
          ' Доступные связи в teacherSubjectMap:',
          Array.from(teacherSubjectMap.subjectToTeacher.entries()),
        )

        // 2. Проверим предметы из оценок
        console.log(' Предметы из оценок:')
        grades.forEach((grade, index) => {
          const subjectId = grade.subjectId || grade.ID_subject
          const subjectName = grade.subjectName
          const hasTeacherInMap = teacherSubjectMap.subjectToTeacher.has(subjectId)
          console.log(
            `${index + 1}. ${subjectName} (ID:${subjectId}) - есть в таблице: ${hasTeacherInMap}`,
          )
        })

        // Получаем все уникальные teacherId из связей и из оценок
        const allTeacherIds = new Set()

        // Из связей
        teacherSubjectMap.teacherToSubjects.forEach((_, teacherId) => {
          allTeacherIds.add(teacherId)
        })

        // Из оценок (на случай, если есть teacherId в оценках)
        grades.forEach((grade) => {
          const teacherId = grade.teacherId || grade.ID_teacher
          if (teacherId) allTeacherIds.add(teacherId)
        })

        console.log(` Всего уникальных преподавателей: ${allTeacherIds.size}`)

        // Загружаем данные всех преподавателей
        const teachersCache = await this.loadTeachersData(Array.from(allTeacherIds))

        // Обогащаем оценки
        return grades.map((grade) => {
          const subjectId = grade.subjectId || grade.ID_subject
          const subjectName = grade.subjectName
          const originalTeacherId = grade.teacherId || grade.ID_teacher

          // 1. Пытаемся найти правильного преподавателя по предмету
          // ВАЖНО: если нет в таблице связей, лучше показывать "Не назначен",
          // чем показывать не того преподавателя
          let correctTeacherId = null
          let teacherSource = 'none'

          if (originalTeacherId) {
            correctTeacherId = originalTeacherId
            teacherSource = 'grade record'
          } else if (teacherSubjectMap.subjectToTeacher.has(subjectId)) {
            // Только если нет в оценке, пробуем из таблицы связей
            correctTeacherId = teacherSubjectMap.subjectToTeacher.get(subjectId)
            teacherSource = 'teachers_subjects table'
          } else {
            teacherSource = 'no teacher assigned'
          }

          // 2. Получаем имя преподавателя
          let teacherName = 'Не назначен'
          let teacherData = null

          if (correctTeacherId && teachersCache[correctTeacherId]) {
            teacherData = teachersCache[correctTeacherId]

            // Используем универсальный метод форматирования
            teacherName = this.formatTeacherName(teacherData)

            console.log(
              ` Преподаватель ${correctTeacherId}: "${teacherName}" (source: ${teacherSource})`,
            )
          } else if (correctTeacherId) {
            // Есть ID, но не загрузились данные
            teacherName = `Преподаватель #${correctTeacherId}`
          }

          // Логируем разницу
          if (originalTeacherId && correctTeacherId && originalTeacherId !== correctTeacherId) {
            console.log(` Корректировка для предмета "${subjectName}":`)
            console.log(`   В оценке: преподаватель ${originalTeacherId}`)
            console.log(`   В таблице: преподаватель ${correctTeacherId} (${teacherName})`)
          }

          return {
            ...grade,
            teacherId: correctTeacherId,
            teacherName: teacherName,
            originalTeacherId: originalTeacherId,
            teacherSource: teacherSource,
            hasCorrectedTeacher:
              originalTeacherId && correctTeacherId && originalTeacherId !== correctTeacherId,
          }
        })
      } catch (error) {
        console.error(' Ошибка в enrichGradesWithCorrectTeachers:', error)
        return grades
      }
    },

    // Добавьте этот метод для форматирования имени
    formatTeacherName(teacherData) {
      if (!teacherData) return 'Не указан'

      // Пробуем все возможные варианты полей
      const lastName =
        teacherData.lastName ||
        teacherData.LastName ||
        teacherData.familyName ||
        teacherData.surname ||
        ''
      const firstName =
        teacherData.firstName ||
        teacherData.FirstName ||
        teacherData.givenName ||
        teacherData.name ||
        ''
      const middleName =
        teacherData.middleName ||
        teacherData.MiddleName ||
        teacherData.patronymic ||
        teacherData.patronym ||
        ''

      let fullName = `${lastName} ${firstName} ${middleName}`.trim()

      // Если пусто, пробуем другие поля
      if (!fullName || fullName === '  ') {
        fullName = teacherData.fullName || teacherData.FullName || teacherData.name || ''
      }

      return fullName || 'Не указан'
    },
    // Метод для загрузки данных преподавателей
    async loadTeachersData(teacherIds) {
      if (!teacherIds || teacherIds.length === 0) return {}

      const teachersCache = {}
      const promises = teacherIds.map(async (teacherId) => {
        try {
          const response = await api.get(`/api/Teachers/${teacherId}`)
          if (response.data) {
            teachersCache[teacherId] = response.data
          }
        } catch (error) {
          console.warn(` Не удалось загрузить преподавателя ${teacherId}:`, error.message)
        }
      })

      await Promise.all(promises)
      console.log(` Загружено данных ${Object.keys(teachersCache).length} преподавателей`)

      return teachersCache
    },

    // Метод для получения последних оценок по каждому предмету
    getLatestGrades(allGrades) {
      if (!allGrades || !Array.isArray(allGrades) || allGrades.length === 0) return []

      // Сортируем по дате (от новых к старым)
      const sortedGrades = [...allGrades].sort((a, b) => {
        const dateA = new Date(a.dateAssigned || a.DateAssigned || a.date || 0)
        const dateB = new Date(b.dateAssigned || b.DateAssigned || b.date || 0)
        return dateB - dateA
      })

      // Берем только последнюю оценку по каждому предмету
      const seenSubjects = new Set()
      const latestGrades = []

      for (const grade of sortedGrades) {
        const subjectName = grade.subjectName || 'Неизвестный предмет'

        if (!seenSubjects.has(subjectName)) {
          seenSubjects.add(subjectName)

          // Форматируем дату как на скриншоте (дд.мм.гггг)
          const date = grade.dateAssigned || grade.DateAssigned || grade.date
          let formattedDate = 'Не указана'
          if (date) {
            try {
              const dateObj = new Date(date)
              formattedDate = dateObj
                .toLocaleDateString('ru-RU', {
                  day: '2-digit',
                  month: '2-digit',
                  year: 'numeric',
                })
                .replace(/\//g, '.')
              // eslint-disable-next-line no-unused-vars
            } catch (e) {
              formattedDate = 'Неверная дата'
            }
          }

          latestGrades.push({
            subjectName: subjectName,
            teacherName: grade.teacherName || 'Не указан',
            score: grade.score || grade.Score || 0,
            date: formattedDate,
            rawDate: date,
            subjectId: grade.subjectId || grade.ID_subject,
            teacherId: grade.teacherId || grade.ID_teacher,
          })
        }

        // Ограничиваем количество (например, 5 последних как на скриншоте)
        if (latestGrades.length >= 5) break
      }

      return latestGrades
    },

    calculateStatistics() {
      if (this.studentData.grades.length > 0) {
        const totalScore = this.studentData.grades.reduce(
          (sum, grade) => sum + (grade.score || 0),
          0,
        )
        this.studentData.averageGrade = (totalScore / this.studentData.grades.length).toFixed(1)
        this.studentData.subjectsCount = new Set(
          this.studentData.grades.map((g) => g.subjectName).filter(Boolean),
        ).size
        this.studentData.performance = Math.min(
          100,
          Math.round((this.studentData.averageGrade / 5) * 100),
        )

        // Устанавливаем дефолтные значения для рейтинга
        this.studentData.rank = 1
        this.studentData.totalInGroup = 25
      } else {
        // Дефолтные значения если нет оценок
        this.studentData.averageGrade = 0
        this.studentData.subjectsCount = 0
        this.studentData.performance = 0
        this.studentData.rank = 0
        this.studentData.totalInGroup = 0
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

        // 1. Сначала создаем демо-рейтинг для мгновенного отображения

        // 2. Затем пытаемся загрузить реальные данные
        await this.tryLoadRealGroupRating(currentStudentId)
      } catch (error) {
        console.error(' Ошибка в loadGroupRating:', error)
        // Демо-рейтинг уже создан, ошибка не критична
      }
    },

    // Метод для генерации инициалов (добавьте этот метод)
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

    // Метод для загрузки реальных данных с правильного эндпоинта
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

    // Альтернативные варианты эндпоинтов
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

    // Преобразование данных из API в формат компонента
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

    // Старый метод для ручного получения данных (оставляем как резервный)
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
          console.log(` Текущий студент на ${currentStudentRank} месте из ${rankedStudents.length}`)
        }
      } catch (error) {
        console.log(' Ошибка при ручном получении данных:', error.message)
      }
    },

    showGrades() {
      this.$router.push('/student/grades')
    },

    getGradeClass(score) {
      if (score >= 4.5) return 'excellent'
      if (score >= 3.5) return 'good'
      if (score >= 2.5) return 'average'
      return 'poor'
    },

    getRankClass(rank) {
      if (rank === 1) return 'rank-gold'
      if (rank <= 3) return 'rank-silver'
      if (rank <= 5) return 'rank-bronze'
      return 'rank-other'
    },

    formatDate(dateString) {
      if (!dateString) return 'Не указана'
      try {
        return new Date(dateString).toLocaleDateString('ru-RU')
        // eslint-disable-next-line no-unused-vars
      } catch (error) {
        return 'Неверная дата'
      }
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
/* Стили остаются точно такими же как у тебя */
.student-dashboard {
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

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 1.5rem;
  padding: 2rem;
}

.stat-card {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
  transition:
    transform 0.2s,
    box-shadow 0.2s;
  position: relative;
  overflow: hidden;
}

.stat-card::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 4px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.stat-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.stat-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1rem;
}

.stat-icon {
  width: 48px;
  height: 48px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.5rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
}
.stat-trend {
  color: #10b981;
  font-weight: 600;
  font-size: 1.25rem;
}

.stat-content h3 {
  font-size: 0.875rem;
  font-weight: 500;
  color: #64748b;
  margin: 0 0 0.5rem 0;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.stat-value {
  font-size: 2rem;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 0.25rem 0;
  line-height: 1;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.stat-label {
  font-size: 0.75rem;
  color: #64748b;
  margin: 0;
}

.content-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1.5rem;
  padding: 0 2rem 2rem;
}

.content-section {
  background: white;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e2e8f0;
  overflow: hidden;
  transition:
    transform 0.2s,
    box-shadow 0.2s;
}

.content-section:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}

.section-header {
  padding: 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.section-header h2 {
  font-size: 1.25rem;
  font-weight: 600;
  color: white;
  margin: 0;
}

.view-all-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 1rem;
  background: rgba(255, 255, 255, 0.2);
  border: 1px solid rgba(255, 255, 255, 0.3);
  border-radius: 8px;
  color: white;
  text-decoration: none;
  font-weight: 500;
  font-size: 0.875rem;
  transition: all 0.2s;
  cursor: pointer;
}

.view-all-btn:hover {
  background: rgba(255, 255, 255, 0.3);
  transform: translateY(-1px);
}

.section-actions {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.group-badge {
  padding: 0.25rem 0.75rem;
  background: rgba(255, 255, 255, 0.2);
  border-radius: 20px;
  font-size: 0.875rem;
  font-weight: 500;
  color: white;
}

.icon-btn {
  padding: 0.5rem;
  background: rgba(255, 255, 255, 0.2);
  border: 1px solid rgba(255, 255, 255, 0.3);
  border-radius: 6px;
  color: white;
  cursor: pointer;
  transition: all 0.2s;
}

.icon-btn:hover {
  background: rgba(255, 255, 255, 0.3);
  transform: translateY(-1px);
}

.grades-card,
.rating-card {
  padding: 1.5rem;
}

.table-container {
  overflow-x: auto;
}

.grades-table {
  width: 100%;
  border-collapse: collapse;
}

.grades-table th {
  background: #f8fafc;
  padding: 0.75rem 1rem;
  text-align: left;
  font-size: 0.75rem;
  font-weight: 600;
  color: #64748b;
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

.rating-list {
  space-y: 0.5rem;
}

.rating-item {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 1rem;
  border-radius: 8px;
  transition: background 0.2s;
  border: 1px solid transparent;
}

.rating-item:hover {
  background: #f8fafc;
}

.rating-item.current {
  background: linear-gradient(135deg, #667eea10 0%, #764ba210 100%);
  border: 1px solid #667eea;
}

.rating-item.top-1 {
  background: linear-gradient(135deg, #fef3c710 0%, #fef7cd10 100%);
  border: 1px solid #f59e0b;
}

.rating-rank {
  flex-shrink: 0;
}

.rank-number {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  border-radius: 6px;
  font-weight: 600;
  font-size: 0.875rem;
}

.rank-number.rank-gold {
  background: #fef3c7;
  color: #d97706;
}
.rank-number.rank-silver {
  background: #f1f5f9;
  color: #475569;
}
.rank-number.rank-bronze {
  background: #fef7cd;
  color: #a16207;
}
.rank-number.rank-other {
  background: #f8fafc;
  color: #64748b;
}

.student-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: #e2e8f0;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 0.875rem;
  color: #475569;
  flex-shrink: 0;
}

.student-avatar.rank-gold {
  background: #fef3c7;
  color: #d97706;
}
.student-avatar.rank-silver {
  background: #f1f5f9;
  color: #475569;
}
.student-avatar.rank-bronze {
  background: #fef7cd;
  color: #a16207;
}

.student-info {
  flex: 1;
}

.student-name {
  display: block;
  font-weight: 500;
  color: #1a202c;
  margin-bottom: 0.25rem;
}

.student-name.current {
  color: #667eea;
  font-weight: 600;
}

.student-stats {
  display: block;
  font-size: 0.875rem;
  color: #64748b;
}

.student-performance {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  flex-shrink: 0;
}

.progress-bar {
  width: 80px;
  height: 6px;
  background: #e2e8f0;
  border-radius: 3px;
  overflow: hidden;
}

.progress-fill {
  height: 100%;
  border-radius: 3px;
  transition: width 0.3s ease;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.progress-fill.rank-gold {
  background: #f59e0b;
}
.progress-fill.rank-silver {
  background: #64748b;
}
.progress-fill.rank-bronze {
  background: #d97706;
}

.performance-text {
  font-size: 0.875rem;
  font-weight: 500;
  color: #475569;
  min-width: 40px;
}

.no-data {
  text-align: center;
  padding: 3rem 2rem;
  color: #64748b;
}

.no-data-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.5;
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
  .content-grid {
    grid-template-columns: 1fr;
  }

  .sidebar {
    width: 240px;
  }
}

@media (max-width: 768px) {
  .student-dashboard {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .stats-grid {
    grid-template-columns: repeat(2, 1fr);
    padding: 1rem;
    gap: 1rem;
  }

  .content-grid {
    padding: 0 1rem 1rem;
    gap: 1rem;
  }
}

@media (max-width: 480px) {
  .stats-grid {
    grid-template-columns: 1fr;
  }

  .section-header {
    flex-direction: column;
    gap: 1rem;
    align-items: flex-start;
  }
}
.menu-item.router-link-active {
  background: rgba(255, 255, 255, 0.15);
  color: white;
  border-left-color: white;
}

.menu-item.router-link-active .menu-icon {
  color: white;
}
</style>
