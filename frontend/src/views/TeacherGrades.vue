<template>
  <div class="teacher-grades">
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
          <router-link to="/teacher/dashboard" class="menu-item">
            <span class="menu-icon">
              <img src="@/icons/icons8-гость-мужчина-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мой профиль</span>
          </router-link>
        </li>
        <li>
          <a href="#" class="menu-item active" @click.prevent>
            <span class="menu-icon">
              <img src="@/icons/icons8-результаты-теста-30.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Мой журнал</span>
          </a>
        </li>
        <li>
          <router-link to="/teacher/groups" class="menu-item">
            <span class="menu-icon">
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Главная"
                class="icon-img"
              />
            </span>
            <span class="menu-text">Мои группы</span>
          </router-link>
        </li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">
            {{ getInitials(teacherName) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ teacherName || `ID: ${teacherId}` }}</span>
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
          <h1>Мой журнал</h1>
          <p class="welcome-text">Управление оценками студентов</p>
        </div>
      </header>

      <div class="content" v-if="!loading">
        <!-- Выбор предмета и группы -->
        <div class="selection-section" v-if="!journalView">
          <div class="selection-card">
            <h2>Выберите предмет и группу</h2>

            <!-- Выбор предмета -->
            <div class="select-group">
              <label for="subject-select">Предмет:</label>
              <select
                id="subject-select"
                v-model="selectedSubjectId"
                @change="onSubjectChange"
                class="form-select"
                :disabled="loadingSubjects"
              >
                <option value="">Выберите предмет</option>
                <option
                  v-for="subject in teacherSubjects"
                  :key="subject.subjectId || subject.id"
                  :value="subject.subjectId || subject.id"
                >
                  {{ subject.subjectName || subject.name }}
                </option>
              </select>
              <div v-if="loadingSubjects" class="loading-small">Загрузка предметов...</div>
            </div>

            <!-- Выбор группы -->
            <div class="select-group" v-if="selectedSubjectId && groups.length > 0">
              <label for="group-select">Группа:</label>
              <select
                id="group-select"
                v-model="selectedGroupId"
                class="form-select"
                :disabled="loadingGroups"
              >
                <option value="">Выберите группу</option>
                <option
                  v-for="group in groups"
                  :key="group.id || group.groupId"
                  :value="group.id || group.groupId"
                >
                  {{ group.name || group.groupName }}
                </option>
              </select>
              <div v-if="loadingGroups" class="loading-small">Загрузка групп...</div>
            </div>

            <!-- Информация о выбранном предмете -->
            <div v-if="selectedSubjectId" class="selection-info">
              <h3>Выбранный предмет:</h3>
              <div class="subject-details">
                <p><strong>Название:</strong> {{ getSelectedSubjectName() }}</p>
                <p v-if="selectedSubjectGroupsInfo">
                  <strong>Доступные группы:</strong> {{ selectedSubjectGroupsInfo }}
                </p>
              </div>
            </div>

            <!-- Кнопка открытия журнала -->
            <div class="action-buttons">
              <button
                @click="openJournal"
                class="btn-primary"
                :disabled="!selectedSubjectId || !selectedGroupId"
              >
                📖 Открыть журнал
              </button>
              <button @click="resetSelection" class="btn-secondary">🔄 Сбросить выбор</button>
              <div class="debug-info" style="color: red; font-size: 12px; margin-top: 10px"></div>
            </div>
          </div>
        </div>

        <!-- Журнал оценок -->
        <div class="journal-section" v-else>
          <div class="journal-header">
            <div class="journal-info">
              <h2>Журнал оценок</h2>
              <div class="journal-details">
                <p><strong>Предмет:</strong> {{ getSelectedSubjectName() }}</p>
                <p><strong>Группа:</strong> {{ getSelectedGroupName() }}</p>
                <p><strong>Преподаватель:</strong> {{ teacherName }}</p>
              </div>
            </div>
            <button @click="backToSelection" class="btn-back">← Назад к выбору</button>
          </div>

          <!-- Таблица студентов и оценок -->
          <div class="journal-table-container">
            <div v-if="loadingStudents" class="loading-state">
              <div class="loading-spinner"></div>
              <p>Загрузка студентов...</p>
            </div>

            <div v-else-if="students.length === 0" class="no-data">
              <p>В этой группе нет студентов</p>
            </div>

            <div v-else class="journal-table-wrapper">
              <table class="journal-table">
                <thead>
                  <tr>
                    <th>№</th>
                    <th>Студент</th>

                    <th>Все оценки</th>
                    <th>Новая оценка</th>
                    <th>Действия</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="(student, index) in students" :key="student.id || student.studentId">
                    <td>{{ index + 1 }}</td>
                    <td>
                      <div class="student-info">
                        <div class="student-avatar">
                          {{ getStudentInitials(student) }}
                        </div>
                        <div class="student-name">
                          {{ getStudentFullName(student) }}
                        </div>
                      </div>
                    </td>

                    <td>
                      <div class="all-grades">
                        <span v-if="student.allGrades && student.allGrades.length > 0">
                          <span
                            v-for="(grade, idx) in student.allGrades"
                            :key="grade.id || idx"
                            class="grade-badge"
                            :class="getGradeClass(grade.score)"
                          >
                            {{ grade.score }}
                            <span v-if="grade.workType" class="grade-work-type"
                              >({{ grade.workType }})</span
                            >
                          </span>
                        </span>
                        <span v-else class="no-grades"> Нет оценок </span>
                      </div>
                    </td>
                    <td>
                      <select
                        v-model="student.newGrade"
                        class="grade-select"
                        @change="validateGrade(student)"
                      >
                        <option value="">Выберите оценку</option>
                        <option value="2">2 - Неудовлетворительно</option>
                        <option value="3">3 - Удовлетворительно</option>
                        <option value="4">4 - Хорошо</option>
                        <option value="5">5 - Отлично</option>
                      </select>
                    </td>
                    <td>
                      <button
                        @click="saveGrade(student)"
                        class="btn-save"
                        :disabled="!student.newGrade || savingGradeId === student.id"
                      >
                        <span v-if="savingGradeId === student.id">💾</span>
                        {{ savingGradeId === student.id ? 'Сохранение...' : 'Сохранить' }}
                      </button>
                    </td>
                    <td></td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Массовое добавление оценок -->
          <div class="bulk-actions" v-if="students.length > 0">
            <div class="bulk-grade-select">
              <label>Массовая оценка для всех:</label>
              <select v-model="bulkGrade" class="form-select">
                <option value="">Выберите оценку</option>
                <option value="2">2</option>
                <option value="3">3</option>
                <option value="4">4</option>
                <option value="5">5</option>
              </select>
              <button @click="applyBulkGrade" class="btn-bulk" :disabled="!bulkGrade">
                Применить ко всем
              </button>
            </div>
          </div>

          <!-- Статистика журнала -->
          <div class="journal-stats" v-if="students.length > 0">
            <h3>Статистика по группе</h3>
            <div class="stats-grid">
              <div class="stat-card">
                <div class="stat-value">{{ students.length }}</div>
                <div class="stat-label">Всего студентов</div>
              </div>
              <div class="stat-card">
                <div class="stat-value">{{ getGradedCount }}</div>
                <div class="stat-label">С оценкой</div>
              </div>
              <div class="stat-card">
                <div class="stat-value">{{ getAverageGrade }}</div>
                <div class="stat-label">Средний балл</div>
              </div>
              <div class="stat-card">
                <div class="stat-value">{{ getWithoutGradeCount }}</div>
                <div class="stat-label">Без оценки</div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Модальное окно истории оценок -->
    </main>
  </div>
</template>

<script>
import api from '@/services/api'
export default {
  name: 'TeacherGrades',

  data() {
    return {
      loading: true,
      loadingSubjects: false,
      loadingGroups: false,
      loadingStudents: false,
      loadingGradeHistory: false,

      teacherId: '',
      teacherName: '',

      teacherSubjects: [],
      selectedSubjectId: '',
      selectedSubjectGroupsInfo: '',

      groups: [],
      selectedGroupId: '',

      students: [],
      journalView: false,

      savingGradeId: null,
      bulkGrade: '',
    }
  },

  computed: {
    getGradedCount() {
      return this.students.filter((s) => s.currentGrade).length
    },

    getWithoutGradeCount() {
      return this.students.filter((s) => !s.currentGrade).length
    },

    getAverageGrade() {
      const grades = this.students
        .filter((s) => s.currentGrade && !isNaN(parseFloat(s.currentGrade)))
        .map((s) => parseFloat(s.currentGrade))

      if (grades.length === 0) return '0.0'

      const sum = grades.reduce((a, b) => a + b, 0)
      return (sum / grades.length).toFixed(1)
    },
  },

  async mounted() {
    console.log('=== ДЕБАГ TeacherGrades.vue ===')
    console.log('localStorage authToken:', localStorage.getItem('authToken'))
    console.log('localStorage userRole:', localStorage.getItem('userRole'))
    console.log('localStorage teacherId:', localStorage.getItem('teacherId'))
    console.log('localStorage userFullName:', localStorage.getItem('userFullName'))
    console.log('===============================')

    await this.checkAuthAndLoadData()
  },

  methods: {
    async checkAuthAndLoadData() {
      try {
        console.log('=== НАЧАЛО ПРОВЕРКИ АУТЕНТИФИКАЦИИ ===')

        // Получаем данные из localStorage
        const token = localStorage.getItem('authToken')
        const userRole = localStorage.getItem('userRole')
        const teacherId = localStorage.getItem('teacherId')
        const teacherName = localStorage.getItem('userFullName')

        console.log(' Данные из localStorage:', {
          token: !!token,
          userRole,
          teacherId,
          teacherName,
        })

        // Проверяем наличие токена и роли
        if (!token) {
          console.log(' Нет токена авторизации')
          this.$router.push('/login')
          return
        }

        if (userRole !== 'teacher') {
          console.log(' Роль не преподаватель:', userRole)
          this.$router.push('/login')
          return
        }

        if (!teacherId || teacherId === 'undefined' || teacherId === 'null') {
          console.log(' ID преподавателя не найден')
          this.$router.push('/login')
          return
        }

        // Сохраняем данные
        this.teacherId = teacherId
        this.teacherName = teacherName || 'Преподаватель'

        console.log(' Аутентификация успешна:', {
          teacherId: this.teacherId,
          teacherName: this.teacherName,
        })

        // Загружаем предметы преподавателя
        await this.loadTeacherSubjects()

        console.log('=== ПРОВЕРКА АУТЕНТИФИКАЦИИ ЗАВЕРШЕНА ===')
      } catch (error) {
        console.error(' КРИТИЧЕСКАЯ Ошибка проверки аутентификации:', error)

        // Проверяем конкретную ошибку авторизации
        if (error.response && error.response.status === 401) {
          console.error(' Ошибка 401 - неавторизован')
          this.error = 'Сессия истекла. Пожалуйста, войдите снова.'
          this.logout()
        } else {
          this.error = error.message || 'Ошибка загрузки данных'
        }
      } finally {
        this.loading = false
      }
    },

    async loadTeacherSubjects() {
      try {
        this.loadingSubjects = true
        console.log(' Загружаем предметы для преподавателя ID:', this.teacherId)

        // Используем endpoint: /api/TeacherSubjects/by-teacher/{teacherId}
        const response = await api.get(`/api/TeacherSubjects/by-teacher/${this.teacherId}`)

        console.log(' Ответ API TeacherSubjects:', response.data)

        if (response.data && Array.isArray(response.data)) {
          // Преобразуем данные в удобный формат
          this.teacherSubjects = response.data.map((item) => {
            // Извлекаем информацию о предмете
            // Структура может быть разной, проверяем разные варианты
            const subject = item.subject || item

            return {
              // ID связи преподаватель-предмет
              id: item.id,

              // ID предмета (проверяем разные варианты)
              subjectId: subject?.id || item.subjectId || item.id,

              // Название предмета (проверяем разные варианты)
              subjectName:
                subject?.subjectName || subject?.name || item.subjectName || 'Неизвестный предмет',

              // Полное название (если есть)
              fullName: subject?.fullName || subject?.subjectName,

              // Дополнительные данные
              ...item,
            }
          })

          console.log(' Преобразованные данные предметов:', this.teacherSubjects)

          if (this.teacherSubjects.length === 0) {
            console.warn(' У преподавателя нет привязанных предметов')
            this.error = 'У вас нет привязанных предметов. Обратитесь к администратору.'
          } else {
            console.log(` Загружено предметов: ${this.teacherSubjects.length}`)
            this.error = null
          }
        } else {
          console.warn(' Предметы не найдены или формат ответа неверный')
          this.teacherSubjects = []
          this.error = 'Не удалось загрузить предметы. Формат ответа неверный.'
        }
      } catch (error) {
        console.error(' Ошибка загрузки предметов:', error)

        // Подробная диагностика ошибки
        if (error.response) {
          console.error(' Статус ошибки:', error.response.status)
          console.error(' Данные ошибки:', error.response.data)
          console.error(' Заголовки:', error.response.headers)

          if (error.response.status === 401) {
            this.error = 'Ошибка авторизации. Пожалуйста, войдите снова.'
            this.logout()
            return
          } else if (error.response.status === 404) {
            this.error = 'Endpoint не найден. Проверьте конфигурацию API.'
          } else {
            this.error = `Ошибка сервера: ${error.response.status} - ${error.response.data?.message || 'Неизвестная ошибка'}`
          }
        } else if (error.request) {
          console.error(' Запрос отправлен, но ответа нет:', error.request)
          this.error = 'Сервер не отвечает. Проверьте подключение к сети.'
        } else {
          console.error(' Ошибка настройки запроса:', error.message)
          this.error = `Ошибка настройки запроса: ${error.message}`
        }

        // Используем демо-данные для разработки
        console.log(' Используем демо-данные для продолжения разработки')
        this.teacherSubjects = this.getDemoSubjects()
        this.error = null // Сбрасываем ошибку для демо-режима
      } finally {
        this.loadingSubjects = false
      }
    },

    getSubjectDisplayName(subject) {
      // Универсальный метод для получения отображаемого имени предмета
      if (!subject) return 'Неизвестный предмет'

      if (subject.subjectName) return subject.subjectName
      if (subject.name) return subject.name
      if (subject.fullName) return subject.fullName
      if (subject.title) return subject.title

      return `Предмет #${subject.subjectId || subject.id || '?'}`
    },

    async onSubjectChange() {
      if (!this.selectedSubjectId) {
        this.groups = []
        this.selectedGroupId = ''
        return
      }

      try {
        this.loadingGroups = true
        this.groups = []
        this.selectedGroupId = ''

        const subjectId = this.selectedSubjectId
        console.log(' Загружаем группу для предмета ID:', subjectId)

        const response = await api.get(`/api/Subjects/group-by-subject/${subjectId}`)
        console.log(' Данные группы от API:', response.data)

        if (response.data) {
          const group = response.data

          // Ключевое исправление: используем iD_group вместо ID_group
          const groupId = group.iD_group // ← вот здесь маленькая D!

          console.log(' Извлеченный groupId (из iD_group):', groupId)

          const groupObject = {
            id: groupId,
            name: group.name || `Группа #${groupId}`,
            groupName: group.name,
            course: group.iD_course || group.course,
            faculty: group.iD_faculty || group.faculty,
            description: group.description,
            originalData: group,
          }

          // Добавляем группу в массив
          this.groups = [groupObject]

          // Устанавливаем selectedGroupId
          this.selectedGroupId = groupId ? groupId.toString() : ''

          console.log(' Группа загружена:', groupObject)
          console.log(' selectedGroupId установлен:', this.selectedGroupId)
          console.log(' Тип selectedGroupId:', typeof this.selectedGroupId)

          this.selectedSubjectGroupsInfo = `Группа: ${groupObject.name}`
        }
      } catch (error) {
        console.error(' Ошибка загрузки группы:', error)
      } finally {
        this.loadingGroups = false
      }
    },

    async openJournal() {
      if (!this.selectedSubjectId || !this.selectedGroupId) {
        alert('Пожалуйста, выберите предмет и группу')
        return
      }

      try {
        console.log('=== НАЧАЛО openJournal() ===')
        this.loadingStudents = true
        this.journalView = true

        const subjectId = this.selectedSubjectId
        const groupId = this.selectedGroupId

        console.log(' Параметры для открытия журнала:', {
          subjectId,
          groupId,
          teacherId: this.teacherId,
          teacherName: this.teacherName,
        })

        // 1. Проверяем токен перед запросом
        const token = localStorage.getItem('authToken')
        console.log(' Токен перед запросом студентов:', token ? 'есть' : 'отсутствует')

        if (!token) {
          console.error(' Токен отсутствует!')
          this.logout()
          return
        }

        // 2. Проверяем teacherId
        if (!this.teacherId) {
          console.error(' teacherId отсутствует!')
          this.$router.push('/login')
          return
        }

        // 3. Получаем список студентов группы
        console.log(' Загружаем студентов группы ID:', groupId)

        let students = []
        let apiError = null

        try {
          // Пробуем разные endpoints
          const endpoints = [
            `/api/Groups/${groupId}/students`,
            `/api/Students/by-group/${groupId}`,
            `/api/Students/group/${groupId}`,
          ]

          for (const endpoint of endpoints) {
            try {
              console.log(` Пробуем endpoint: ${endpoint}`)
              const response = await api.get(endpoint)
              console.log(` Ответ от ${endpoint}:`, response)

              if (response.data && Array.isArray(response.data)) {
                students = response.data
                console.log(` Студенты загружены через ${endpoint}: ${students.length} чел.`)
                break
              } else {
                console.warn(` Ответ от ${endpoint} не содержит массива данных:`, response.data)
              }
            } catch (e) {
              console.log(` ${endpoint} не сработал:`, e.message)
              console.log(' Детали ошибки:', e.response?.status, e.response?.data)
              apiError = e
            }
          }

          // Если ни один endpoint не сработал
          if (students.length === 0) {
            console.log(' Используем демо-данные студентов (режим разработки)')
            students = this.getDemoStudents(groupId)
          }
        } catch (error) {
          console.error(' Общая ошибка загрузки студентов:', error)

          // Проверяем, если это ошибка авторизации
          if (error.response?.status === 401) {
            console.error(' Ошибка 401 - неавторизован при загрузке студентов')
            this.error = 'Сессия истекла. Пожалуйста, войдите снова.'
            this.logout()
            return
          }

          apiError = error
          students = this.getDemoStudents(groupId) // Для разработки
        }

        // 4. Форматируем студентов для таблицы
        console.log(' Форматируем студентов...')
        this.students = students.map((student, index) => ({
          id:
            student.ID_student ||
            student.id ||
            student.studentId ||
            student.iD_student ||
            index + 1,
          iD_student: student.ID_student || student.id || student.studentId || student.iD_student, // Важно для API!
          firstName: student.firstName || student.FirstName || student.name || 'Имя',
          lastName: student.lastName || student.LastName || student.surname || 'Фамилия',
          fullName:
            student.fullName ||
            (student.lastName && student.firstName
              ? `${student.lastName} ${student.firstName}`
              : student.name || `Студент ${index + 1}`),
          email: student.email || '',

          allGrades: [], // ← все оценки по предмету
          currentGrade: null, // ← текущая (последняя) оценка
          newGrade: '',
          isLoadingGrade: false,
          originalData: student,
        }))

        console.log(' Студенты подготовлены:', this.students)

        // 5. Загружаем текущие оценки студентов по предмету
        console.log(' Загружаем текущие оценки...')
        await this.loadAllGrades()

        console.log(' Журнал успешно открыт!')
      } catch (error) {
        console.error(' Критическая ошибка при открытии журнала:', error)

        // Проверяем тип ошибки
        if (error.response?.status === 401) {
          console.error(' Ошибка 401 - требуется авторизация')
          this.error = 'Сессия истекла. Пожалуйста, войдите снова.'
          this.logout()
        } else {
          this.error = 'Не удалось открыть журнал. Попробуйте еще раз.'
          console.log(' Переключаемся в демо-режим')

          // Показываем демо-студентов для разработки
          this.students = this.getDemoStudents(this.selectedGroupId || '1')
          await this.loadCurrentGrades()
        }
      } finally {
        this.loadingStudents = false
        console.log('=== КОНЕЦ openJournal() ===')
      }
    },
    async loadAllGrades() {
      try {
        console.log(' Загрузка оценок для предмета:', this.selectedSubjectId)

        const subjectId = parseInt(this.selectedSubjectId)

        // Загружаем оценки для всех студентов параллельно
        const gradePromises = this.students.map(async (student) => {
          try {
            const studentId = student.iD_student || student.id

            // Получаем ВСЕ оценки студента
            const response = await api.get(`/api/Grades/student/${studentId}`)

            if (response.data && Array.isArray(response.data)) {
              // Фильтруем оценки только по выбранному предмету
              const gradesForSubject = response.data.filter((grade) => grade.subjectId == subjectId)

              // Сохраняем все оценки по предмету (уже без дубликатов от бэкенда)
              student.allGrades = gradesForSubject

              // Устанавливаем текущую (последнюю) оценку
              if (gradesForSubject.length > 0) {
                // Сортируем по дате от новой к старой
                const sortedGrades = [...gradesForSubject].sort(
                  (a, b) => new Date(b.dateAssigned) - new Date(a.dateAssigned),
                )
                student.currentGrade = sortedGrades[0].score

                console.log(
                  ` Студент ${studentId}: ${gradesForSubject.length} оценок, текущая: ${student.currentGrade}`,
                )
              } else {
                student.currentGrade = null
                console.log(`Студент ${studentId}: нет оценок по этому предмету`)
              }
            } else {
              student.allGrades = []
              student.currentGrade = null
            }
          } catch (error) {
            console.warn(` Ошибка загрузки оценок для студента ${student.id}:`, error.message)

            // Обработка ошибок (оставляем на ваше усмотрение)
            student.allGrades = []
            student.currentGrade = null
          }
        })

        await Promise.all(gradePromises)
        console.log(' Все оценки успешно загружены')
      } catch (error) {
        console.error('Общая ошибка загрузки оценок:', error)

        // Обработка ошибок для всех студентов
        this.students.forEach((student) => {
          student.allGrades = []
          student.currentGrade = null
        })

        if (error.response?.status === 401) {
          throw error // Пробрасываем ошибку авторизации
        }
      }
    },

    async saveGrade(student) {
      console.log('=== НАЧАЛО saveGrade ===')

      if (!student.newGrade) {
        alert('Выберите оценку для сохранения')
        return
      }

      try {
        student.isLoadingGrade = true
        this.savingGradeId = student.id

        // 1. Получаем правильный student ID
        const studentId = student.iD_student || student.id
        if (!studentId || studentId === 0) {
          console.error(' Неверный student ID:', studentId)
          alert('Ошибка: Неверный ID студента')
          return
        }

        // 2. Преобразуем subjectId в число
        const subjectId = parseInt(this.selectedSubjectId)
        if (!subjectId || isNaN(subjectId) || subjectId === 0) {
          console.error(' Неверный subject ID:', this.selectedSubjectId)
          alert('Ошибка: Неверный ID предмета')
          return
        }

        // 3. Получаем teacherId
        const teacherId = parseInt(this.teacherId)
        if (!teacherId || isNaN(teacherId) || teacherId === 0) {
          console.error(' Неверный teacher ID:', this.teacherId)
          alert('Ошибка: Неверный ID преподавателя')
          return
        }

        // 4. Создаем данные в правильном формате (ВКЛЮЧАЯ ID_teacher!)
        const gradeData = {
          iD_student: parseInt(studentId),
          iD_subject: subjectId,
          iD_teacher: teacherId, // ← ДОБАВЛЕНО ОБЯЗАТЕЛЬНОЕ ПОЛЕ!
          score: parseInt(student.newGrade),
          dateAssigned: new Date().toISOString(),
        }

        console.log(' Данные для сохранения:', gradeData)
        console.log(' Отправляем POST на /api/Grades')

        // 5. Отправляем запрос
        const response = await api.post('/api/Grades', gradeData)

        console.log(' Ответ от сервера:', response)
        console.log(' Данные ответа:', response.data)

        if (response.data) {
          await this.loadAllGrades()
          // Обновляем текущую оценку
          student.currentGrade = student.newGrade
          student.newGrade = ''

          console.log(' Оценка сохранена успешно')
          alert(` Оценка ${gradeData.score} сохранена для ${student.fullName}`)
        }
      } catch (error) {
        console.error(' Ошибка сохранения оценки:', error)
        console.log(' Статус ошибки:', error.response?.status)
        console.log('Данные ошибки:', error.response?.data)

        // ОБРАБОТКА ОШИБКИ ВАЛИДАЦИИ
        if (error.response?.status === 400) {
          let errorMsg = 'Неверные данные'

          if (error.response.data?.errors) {
            const errors = error.response.data.errors
            errorMsg = Object.entries(errors)
              .map(([field, messages]) => `${field}: ${messages.join(', ')}`)
              .join('\n')
          } else if (error.response.data?.message) {
            errorMsg = error.response.data.message
          } else if (typeof error.response.data === 'string') {
            errorMsg = error.response.data
          } else if (typeof error.response.data === 'object') {
            errorMsg = JSON.stringify(error.response.data)
          }

          console.error(' Ошибка валидации:', errorMsg)
          alert(`Ошибка валидации:\n${errorMsg}`)
        } else if (error.response?.status === 401) {
          alert('Ошибка авторизации. Пожалуйста, войдите снова.')
        } else {
          alert(`Ошибка сохранения оценки: ${error.message || 'Неизвестная ошибка'}`)
        }
      } finally {
        student.isLoadingGrade = false
        this.savingGradeId = null
        console.log('=== КОНЕЦ saveGrade ===')
      }
    },

    async applyBulkGrade() {
      if (!this.bulkGrade || !confirm(`Применить оценку "${this.bulkGrade}" всем студентам?`)) {
        return
      }

      try {
        console.log(' Массовое добавление оценок:', this.bulkGrade)
        console.log(' Предмет ID:', this.selectedSubjectId)
        console.log(' Количество студентов:', this.students.length)

        // Создаем массив промисов для каждого студента
        const promises = this.students.map(async (student) => {
          try {
            const studentId = student.iD_student || student.id

            // Подготавливаем данные для API
            const requestData = {
              ID_student: studentId,
              ID_subject: parseInt(this.selectedSubjectId),
              ID_teacher: this.teacherId, // Убедитесь, что teacherId определен
              Score: parseFloat(this.bulkGrade), // Преобразуем в число
              DateAssigned: new Date().toISOString(),
              // Если нужно:
              CreatedBy: this.currentUser || 'teacher',
            }

            console.log(` Отправка для студента ${studentId}:`, requestData)

            // ВАЖНО: Отправляем реальный запрос на бэкенд
            const response = await api.post('/api/Grades', requestData)

            console.log(` Успешно для студента ${studentId}:`, response.data)

            return { success: true, studentId, data: response.data }
          } catch (error) {
            console.error(` Ошибка для студента ${student.id}:`, {
              message: error.message,
              response: error.response?.data,
            })
            return {
              success: false,
              studentId: student.id,
              error: error.response?.data || error.message,
            }
          }
        })

        // Ждем выполнения всех запросов
        const results = await Promise.all(promises)

        // Анализируем результаты
        const successful = results.filter((r) => r.success)
        const failed = results.filter((r) => !r.success)

        console.log(` Итоги: ${successful.length} успешно, ${failed.length} с ошибками`)

        // Перезагружаем оценки
        await this.loadAllGrades()

        // Показываем результат пользователю
        if (failed.length === 0) {
          alert(
            ` Оценка "${this.bulkGrade}" успешно применена всем ${successful.length} студентам!`,
          )
        } else {
          alert(
            ` Оценка применена ${successful.length} студентам, ошибок: ${failed.length}\n\nПроверьте консоль для деталей.`,
          )
        }

        this.bulkGrade = ''
      } catch (error) {
        console.error(' Критическая ошибка массового добавления:', error)
        alert(' Произошла критическая ошибка при добавлении оценок')
      }
    },

    validateGrade(student) {
      // Валидация оценки
      if (student.newGrade && !['2', '3', '4', '5'].includes(student.newGrade)) {
        alert('Некорректная оценка. Допустимые значения: 2, 3, 4, 5')
        student.newGrade = ''
      }
    },

    getSelectedSubjectName() {
      const subject = this.teacherSubjects.find(
        (s) => (s.subjectId || s.id) == this.selectedSubjectId,
      )
      return subject ? subject.subjectName || subject.name : 'Неизвестный предмет'
    },

    getSelectedGroupName() {
      const group = this.groups.find((g) => (g.id || g.groupId) == this.selectedGroupId)
      return group ? group.name || group.groupName : 'Неизвестная группа'
    },

    getStudentInitials(student) {
      const fullName = this.getStudentFullName(student)
      if (!fullName) return 'С'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
    },

    getStudentFullName(student) {
      return (
        student.fullName ||
        (student.lastName && student.firstName
          ? `${student.lastName} ${student.firstName}`
          : 'Студент')
      )
    },

    getGradeClass(grade) {
      if (!grade) return ''

      const numGrade = parseFloat(grade)
      if (numGrade === 5) return 'grade-excellent'
      if (numGrade === 4) return 'grade-good'
      if (numGrade === 3) return 'grade-satisfactory'
      if (numGrade === 2) return 'grade-unsatisfactory'
      return ''
    },

    getInitials(fullName) {
      if (!fullName) return 'П'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
    },

    formatDate(dateString) {
      if (!dateString) return 'Не указана'
      const date = new Date(dateString)
      return date.toLocaleDateString('ru-RU')
    },

    resetSelection() {
      this.selectedSubjectId = ''
      this.selectedGroupId = ''
      this.groups = []
      this.students = []
      this.journalView = false
    },

    backToSelection() {
      this.journalView = false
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
/* Основные стили как у профиля */
.teacher-grades {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
  justify-content: center;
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

.menu-item.router-link-exact-active {
  background: rgba(255, 255, 255, 0.15);
  color: white;
  border-left-color: white;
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
  max-width: 1400px;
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
  font-size: 1.8rem;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 0.5rem 0;
}

.welcome-text {
  color: #64748b;
  margin: 0;
}

.content {
  padding: 2rem;
  display: flex;
  flex-direction: column;
}

/* Стили для выбора предмета и группы */
.selection-section {
  display: flex;
  justify-content: center;
  width: 100%;
}

.selection-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.08);
  padding: 2rem;
  width: 100%;
  max-width: 800px;
}

.selection-card h2 {
  color: #1a202c;
  margin-bottom: 2rem;
  text-align: center;
  font-size: 1.5rem;
}

.select-group {
  margin-bottom: 1.5rem;
}

.select-group label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 600;
  color: #4a5568;
}

.form-select {
  width: 100%;
  padding: 0.75rem;
  border: 2px solid #e2e8f0;
  border-radius: 8px;
  font-size: 1rem;
  transition: all 0.2s;
  background-color: white;
}

.form-select:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.form-select:disabled {
  background-color: #f7fafc;
  cursor: not-allowed;
}

.loading-small {
  margin-top: 0.5rem;
  color: #718096;
  font-size: 0.875rem;
}

.selection-info {
  background: #f8fafc;
  border-radius: 8px;
  padding: 1rem;
  margin: 1.5rem 0;
}

.selection-info h3 {
  margin: 0 0 1rem 0;
  color: #4a5568;
  font-size: 1rem;
}

.subject-details p {
  margin: 0.5rem 0;
  color: #2d3748;
}

.action-buttons {
  display: flex;
  gap: 1rem;
  margin-top: 2rem;
  justify-content: center;
}

.btn-primary {
  padding: 0.75rem 2rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 600;
  font-size: 1rem;
  cursor: pointer;
  transition: all 0.2s;
}

.btn-primary:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

.btn-primary:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn-secondary {
  padding: 0.75rem 2rem;
  background: white;
  color: #4a5568;
  border: 2px solid #e2e8f0;
  border-radius: 8px;
  font-weight: 600;
  font-size: 1rem;
  cursor: pointer;
  transition: all 0.2s;
}

.btn-secondary:hover {
  background: #f7fafc;
  border-color: #cbd5e0;
}

/* Стили для журнала */
.journal-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 2rem;
  padding-bottom: 1rem;
  border-bottom: 2px solid #e2e8f0;
}

.journal-info h2 {
  margin: 0 0 1rem 0;
  color: #1a202c;
}

.journal-details {
  display: flex;
  flex-wrap: wrap;
  gap: 1.5rem;
}

.journal-details p {
  margin: 0;
  color: #4a5568;
}

.btn-back {
  padding: 0.75rem 1.5rem;
  background: #e2e8f0;
  color: #4a5568;
  border: none;
  border-radius: 8px;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s;
}

.btn-back:hover {
  background: #cbd5e0;
}

.journal-table-container {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
  overflow: hidden;
  margin-bottom: 2rem;
}

.journal-table-wrapper {
  overflow-x: auto;
}

.journal-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 1000px;
}

.journal-table th {
  background: #f7fafc;
  padding: 1rem;
  text-align: left;
  font-weight: 600;
  color: #4a5568;
  border-bottom: 2px solid #e2e8f0;
}

.journal-table td {
  padding: 1rem;
  border-bottom: 1px solid #edf2f7;
}

.journal-table tr:hover {
  background-color: #fafbff;
}

.student-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.student-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-weight: 600;
  font-size: 0.875rem;
}

.student-name {
  font-weight: 500;
  color: #2d3748;
}

.current-grade {
  font-weight: 700;
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.875rem;
}

.grade-excellent {
  background: #d1fae5;
  color: #065f46;
}

.grade-good {
  background: #dbeafe;
  color: #1e40af;
}

.grade-satisfactory {
  background: #fef3c7;
  color: #92400e;
}

.grade-unsatisfactory {
  background: #fee2e2;
  color: #991b1b;
}

.grade-special {
  background: #f3f4f6;
  color: #4b5563;
}

.grade-select {
  padding: 0.5rem;
  border: 2px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.875rem;
  min-width: 140px;
}

.grade-select:focus {
  outline: none;
  border-color: #667eea;
}

.btn-save {
  padding: 0.5rem 1rem;
  background: #10b981;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 600;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s;
  min-width: 120px;
}

.btn-save:hover:not(:disabled) {
  background: #059669;
  transform: translateY(-1px);
}

.btn-save:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn-history {
  padding: 0.5rem 1rem;
  background: #8b5cf6;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 600;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s;
}

.btn-history:hover {
  background: #7c3aed;
  transform: translateY(-1px);
}

/* Массовые действия */
.bulk-actions {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  margin-bottom: 2rem;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
}

.bulk-grade-select {
  display: flex;
  align-items: center;
  gap: 1rem;
  flex-wrap: wrap;
}

.bulk-grade-select label {
  font-weight: 600;
  color: #4a5568;
}

.btn-bulk {
  padding: 0.75rem 1.5rem;
  background: #3b82f6;
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s;
}

.btn-bulk:hover:not(:disabled) {
  background: #2563eb;
  transform: translateY(-1px);
}

.btn-bulk:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

/* Статистика журнала */
.journal-stats {
  background: white;
  border-radius: 12px;
  padding: 2rem;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
}

.journal-stats h3 {
  margin: 0 0 1.5rem 0;
  color: #1a202c;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1rem;
}

.stat-card {
  background: #f8fafc;
  border-radius: 8px;
  padding: 1.5rem;
  text-align: center;
  border: 1px solid #e2e8f0;
}

.stat-card .stat-value {
  font-size: 2rem;
  font-weight: 700;
  color: #667eea;
  margin-bottom: 0.5rem;
}

.stat-card .stat-label {
  color: #718096;
  font-size: 0.875rem;
}

/* Модальное окно */
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.modal-content {
  background: white;
  border-radius: 12px;
  width: 90%;
  max-width: 800px;
  max-height: 80vh;
  overflow: hidden;
  box-shadow: 0 20px 40px rgba(0, 0, 0, 0.2);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1.5rem;
  background: #f7fafc;
  border-bottom: 1px solid #e2e8f0;
}

.modal-header h3 {
  margin: 0;
  color: #1a202c;
}

.modal-close {
  background: none;
  border: none;
  font-size: 2rem;
  color: #718096;
  cursor: pointer;
  padding: 0;
  line-height: 1;
}

.modal-close:hover {
  color: #4a5568;
}

.modal-body {
  padding: 1.5rem;
  max-height: 60vh;
  overflow-y: auto;
}

.history-table {
  width: 100%;
  border-collapse: collapse;
}

.history-table th {
  background: #f7fafc;
  padding: 0.75rem;
  text-align: left;
  font-weight: 600;
  color: #4a5568;
  border-bottom: 2px solid #e2e8f0;
}

.history-table td {
  padding: 0.75rem;
  border-bottom: 1px solid #edf2f7;
}

/* Состояния загрузки */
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

.no-data {
  text-align: center;
  padding: 3rem;
  color: #718096;
}

/* Адаптивность */
@media (max-width: 1024px) {
  .sidebar {
    width: 240px;
  }

  .journal-details {
    flex-direction: column;
    gap: 0.5rem;
  }
}

@media (max-width: 768px) {
  .teacher-grades {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .content {
    padding: 1rem;
  }

  .action-buttons {
    flex-direction: column;
  }

  .bulk-grade-select {
    flex-direction: column;
    align-items: stretch;
  }

  .journal-header {
    flex-direction: column;
    gap: 1rem;
  }

  .btn-back {
    align-self: flex-start;
  }

  .modal-content {
    width: 95%;
    margin: 1rem;
  }
}

@media (max-width: 480px) {
  .selection-card,
  .journal-table-container,
  .bulk-actions,
  .journal-stats {
    padding: 1rem;
  }

  .stats-grid {
    grid-template-columns: 1fr;
  }
}
</style>
