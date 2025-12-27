<template>
  <div class="admin-grades">
    <!-- Боковое меню -->
    <nav class="sidebar">
      <div class="sidebar-header">
        <div class="logo">
          <span class="logo-icon">
            <img src="@/icons/icons8-graduation-cap-48.png" class="icon-png" />
          </span>
        </div>
        <h2>Панель администратора</h2>
      </div>

      <ul class="sidebar-menu">
        <li>
          <router-link to="/admin/dashboard" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-главная-страница-48.png" alt="Главная" class="icon-img" />
            </span>
            <span class="menu-text">Главная</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/users" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-гость-мужчина-48.png" alt="Пользователи" class="icon-img" />
            </span>
            <span class="menu-text">Пользователи</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/groups" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Группы"
                class="icon-img"
              />
            </span>
            <span class="menu-text">Группы</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/subjects" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-книги-32.png" alt="Предметы" class="icon-img" />
            </span>
            <span class="menu-text">Предметы</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/grades" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-кубок-48.png" alt="Журналы" class="icon-img" />
            </span>
            <span class="menu-text">Журналы</span>
          </router-link>
        </li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">
            {{ getInitials(adminData.name) }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ adminData.name || 'Администратор' }}</span>
            <span class="user-role">Администратор системы</span>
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
          <h1>Журнал оценок</h1>
          <p class="welcome-text">Просмотр и управление оценками всех студентов</p>
        </div>
        <div class="header-right">
          <button @click="refreshData" class="refresh-btn">
            <span class="refresh-icon">↻</span>
            Обновить данные
          </button>
        </div>
      </header>

      <div class="content" v-if="!loading">
        <!-- Выбор группы и предмета -->
        <div class="selection-section" v-if="!journalView">
          <div class="selection-card">
            <h2>Выберите группу и предмет</h2>

            <!-- Выбор группы -->
            <div class="select-group">
              <label for="group-select">Группа:</label>
              <select
                id="group-select"
                v-model="selectedGroupId"
                @change="onGroupChange"
                class="form-select"
                :disabled="loadingGroups"
              >
                <option value="">Выберите группу</option>
                <option
                  v-for="group in groups"
                  :key="group.id || group.groupId"
                  :value="String(group.id || group.groupId)"
                >
                  {{ group.name || group.groupName }}
                </option>
              </select>
              <div v-if="loadingGroups" class="loading-small">Загрузка групп...</div>
            </div>

            <!-- Выбор предмета -->
            <div class="select-group" v-if="selectedGroupId && subjects.length > 0">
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
                  v-for="subject in subjects"
                  :key="subject.id || subject.subjectId"
                  :value="subject.id || subject.subjectId"
                >
                  {{ subject.name || subject.subjectName }}
                </option>
              </select>
              <div v-if="loadingSubjects" class="loading-small">Загрузка предметов...</div>
            </div>

            <!-- Информация о выбранном -->
            <div v-if="selectedGroupId" class="selection-info">
              <div class="info-row">
                <p><strong>Выбранная группа:</strong> {{ getSelectedGroupName() }}</p>
                <p v-if="selectedSubjectId">
                  <strong>Выбранный предмет:</strong> {{ getSelectedSubjectName() }}
                </p>
                <p v-if="selectedGroupId && !selectedSubjectId && subjects.length === 0">
                  <strong>Статус:</strong> Для этой группы не найдено предметов
                </p>
                <p v-if="selectedGroupId && !selectedSubjectId && subjects.length > 0">
                  <strong>Статус:</strong> Выберите предмет из списка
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
            </div>
          </div>
        </div>

        <!-- Журнал оценок -->
        <div class="journal-section" v-else>
          <div class="journal-header">
            <div class="journal-info">
              <h2>Журнал оценок</h2>
              <div class="journal-details">
                <p><strong>Группа:</strong> {{ getSelectedGroupName() }}</p>
                <p><strong>Предмет:</strong> {{ getSelectedSubjectName() }}</p>
                <p><strong>Всего студентов:</strong> {{ students.length }}</p>
              </div>
            </div>
            <div class="journal-actions">
              <button @click="backToSelection" class="btn-back">← Назад к выбору</button>
            </div>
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
                    <th>Средний балл</th>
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
                            :title="`Оценка - ${formatDate(grade.dateAssigned)}`"
                          >
                            {{ grade.score }}
                            <!-- Кнопка редактирования оценки -->
                            <button
                              @click="editGrade(student, grade)"
                              class="grade-edit-btn"
                              title="Изменить оценку"
                            >
                              <span class="button-icon">
                                <img
                                  src="@/icons/icons8-карандаш-24.png"
                                  alt="Редактировать"
                                  class="pencil-icon"
                                />
                              </span>
                            </button>
                            <button
                              @click="deleteGrade(grade.id, student)"
                              class="grade-delete-btn"
                              title="Удалить оценку"
                            >
                              <span class="button-icon">
                                <img
                                  src="@/icons/icons8-мусорка-24.png"
                                  alt="Удалить"
                                  class="pencil-icon"
                                />
                              </span>
                            </button>
                          </span>
                        </span>
                        <span v-else class="no-grades"> Нет оценок </span>
                      </div>
                    </td>
                    <td>
                      <span
                        class="average-grade"
                        :class="getAverageGradeClass(student.averageGrade)"
                      >
                        {{ student.averageGrade ? student.averageGrade.toFixed(2) : '—' }}
                      </span>
                    </td>
                    <td>
                      <div class="new-grade-controls">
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
                      </div>
                    </td>
                    <td>
                      <div class="action-buttons">
                        <button
                          @click="saveGrade(student)"
                          class="btn-save"
                          :disabled="!student.newGrade || savingGradeId === student.id"
                          :title="!student.newGrade ? 'Выберите оценку' : 'Сохранить оценку'"
                        >
                          <span v-if="savingGradeId === student.id"></span>
                          {{ savingGradeId === student.id ? 'Сохранение...' : ' Сохранить' }}
                        </button>
                      </div>
                    </td>
                  </tr>
                </tbody>
              </table>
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
                <div class="stat-label">С оценками</div>
              </div>
              <div class="stat-card">
                <div class="stat-value">{{ getAverageGroupGrade }}</div>
                <div class="stat-label">Средний балл</div>
              </div>
              <div class="stat-card">
                <div class="stat-value">{{ getWithoutGradeCount }}</div>
                <div class="stat-label">Без оценок</div>
              </div>
              <div class="stat-card">
                <div class="stat-value">{{ getExcellentCount }}</div>
                <div class="stat-label">Отличники (5)</div>
              </div>
              <div class="stat-card">
                <div class="stat-value">{{ getUnsatisfactoryCount }}</div>
                <div class="stat-label">Неудовл. (2)</div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Загрузка -->
      <div v-if="loading" class="loading-state">
        <div class="loading-spinner"></div>
        <p>Загрузка данных...</p>
      </div>

      <!-- Модальное окно истории оценок -->
      <div v-if="showGradeHistory" class="modal-overlay" @click.self="closeGradeHistory">
        <div class="modal-content">
          <div class="modal-header">
            <h3>История оценок: {{ selectedStudent?.fullName }}</h3>
            <button @click="closeGradeHistory" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div v-if="loadingGradeHistory" class="loading-small">Загрузка истории...</div>
            <div v-else-if="gradeHistory.length === 0" class="no-data">Нет истории оценок</div>
            <table v-else class="history-table">
              <thead>
                <tr>
                  <th>Дата</th>
                  <th>Оценка</th>
                  <th>Предмет</th>
                  <th>Действия</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="grade in gradeHistory" :key="grade.id">
                  <td>{{ formatDate(grade.dateAssigned) }}</td>
                  <td>
                    <span class="grade-badge" :class="getGradeClass(grade.score)">
                      {{ grade.score }}
                    </span>
                  </td>
                  <td>{{ grade.subjectName || getSelectedSubjectName() }}</td>
                  <td>
                    <button
                      @click="editGrade(selectedStudent, grade)"
                      class="btn-edit"
                      title="Изменить оценку"
                    >
                      Изменить
                    </button>
                    <button
                      @click="deleteGrade(grade.id, selectedStudent)"
                      class="btn-delete"
                      title="Удалить оценку"
                    >
                      Удалить
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- Модальное окно редактирования оценки -->
      <div v-if="showEditModal" class="modal-overlay" @click.self="closeEditModal">
        <div class="modal-content">
          <div class="modal-header">
            <h3>Изменение оценки</h3>
            <button @click="closeEditModal" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div class="edit-grade-form">
              <p><strong>Студент:</strong> {{ editingStudent?.fullName }}</p>
              <div class="form-group">
                <label for="edit-grade">Новая оценка:</label>
                <select id="edit-grade" v-model="editingGrade.score" class="form-select">
                  <option value="2">2 - Неудовлетворительно</option>
                  <option value="3">3 - Удовлетворительно</option>
                  <option value="4">4 - Хорошо</option>
                  <option value="5">5 - Отлично</option>
                </select>
              </div>
              <div class="form-actions">
                <button @click="updateGrade" class="btn-save">Сохранить</button>
                <button @click="closeEditModal" class="btn-secondary">Отмена</button>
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
  name: 'AdminGrades',
  data() {
    return {
      loading: false,
      loadingGroups: false,
      loadingSubjects: false,
      loadingStudents: false,
      loadingGradeHistory: false,

      adminData: {
        name: 'Администратор системы',
      },

      groups: [],
      subjects: [],
      students: [],

      selectedGroupId: '',
      selectedSubjectId: '',
      journalView: false,

      savingGradeId: null,

      // История оценок
      showGradeHistory: false,
      gradeHistory: [],
      selectedStudent: null,

      // Редактирование оценки
      showEditModal: false,
      editingStudent: null,
      editingGrade: null,

      // Храним оригинальные оценки, чтобы они не менялись при обновлении
      originalGrades: {},
    }
  },

  computed: {
    getGradedCount() {
      return this.students.filter((s) => s.allGrades && s.allGrades.length > 0).length
    },

    getWithoutGradeCount() {
      return this.students.filter((s) => !s.allGrades || s.allGrades.length === 0).length
    },

    getExcellentCount() {
      return this.students.filter((s) => s.averageGrade && s.averageGrade >= 4.5).length
    },

    getUnsatisfactoryCount() {
      return this.students.filter((s) => s.averageGrade && s.averageGrade < 3).length
    },

    getAverageGroupGrade() {
      const grades = this.students
        .filter((s) => s.averageGrade && !isNaN(s.averageGrade))
        .map((s) => s.averageGrade)

      if (grades.length === 0) return '0.0'

      const sum = grades.reduce((a, b) => a + b, 0)
      return (sum / grades.length).toFixed(2)
    },
  },

  async mounted() {
    await this.checkAuthAndLoadData()
  },

  methods: {
    async checkAuthAndLoadData() {
      try {
        const token = localStorage.getItem('authToken')
        const userRole = localStorage.getItem('userRole')

        if (!token || userRole !== 'admin') {
          this.$router.push('/login')
          return
        }

        await this.loadAllGroups()
      } catch (error) {
        console.error('Ошибка загрузки данных:', error)
      }
    },
    onSubjectChange() {
      console.log('=== onSubjectChange ===')
      console.log(
        'Новый selectedSubjectId:',
        this.selectedSubjectId,
        'тип:',
        typeof this.selectedSubjectId,
      )
      console.log('Кнопка активна?', !!(this.selectedSubjectId && this.selectedGroupId))
      console.log('=== /onSubjectChange ===')
    },
    async loadAllGroups() {
      try {
        this.loadingGroups = true
        console.log('Загружаем группы...')

        const response = await api.get('/api/Groups')
        console.log('Сырой ответ от API Groups:', response.data)

        if (response.data && Array.isArray(response.data)) {
          // Проверяем структуру данных групп
          const sampleGroup = response.data[0]
          console.log('Первая группа:', sampleGroup)
          console.log('Поля первой группы:', sampleGroup ? Object.keys(sampleGroup) : 'Нет данных')

          this.groups = response.data
            .filter((group) => !group.isDeleted)
            .map((group) => {
              // ИСПРАВЛЕНО: Используем iD_group вместо id
              const groupId = group.iD_group // ← ВОТ ЭТО ПОЛЕ
              const groupName = group.name || group.groupName

              console.log(`Группа: ID=${groupId}, Name=${groupName}`)

              return {
                id: groupId, // Теперь будет правильное значение
                name: groupName,
                groupName: groupName,
                description: group.description,
                facultyName: group.facultyName,
                courseNumber: group.courseNumber,
                studentsCount: group.studentsCount,
                // Сохраняем оригинальный объект для отладки
                _original: group,
              }
            })

          console.log(`Загружено групп: ${this.groups.length}`)
          console.log('Обработанные группы:', this.groups)
        } else {
          console.warn('Группы не найдены или формат ответа неверный')
          this.groups = this.getDemoGroups()
        }
      } catch (error) {
        console.error('Ошибка загрузки групп:', error)
        this.groups = this.getDemoGroups()
      } finally {
        this.loadingGroups = false
        this.loading = false
      }
    },
    async loadStudentsForGroup() {
      try {
        console.log(`Загружаем студентов для группы ID: ${this.selectedGroupId}`)

        const response = await api.get(`/api/Students/by-group/${this.selectedGroupId}`)

        console.log('Полный ответ от API Students/by-group:', response.data)

        if (response.data && Array.isArray(response.data)) {
          this.students = response.data
            .filter((student) => !student.isDeleted)
            .map((student, index) => {
              // ВАЖНО: Дебаг для понимания структуры
              console.log(`Студент ${index}:`, student)
              console.log('Все поля студента:', Object.keys(student))

              // Ищем ID разными способами
              let studentId = null

              // 1. Пробуем разные варианты полей с ID
              const possibleIdFields = [
                'iD',
                'ID',
                'id',
                'studentId',
                'iD_student',
                'userId',
                'iD_user',
              ]
              for (const field of possibleIdFields) {
                if (student[field] !== undefined && student[field] !== null) {
                  studentId = student[field]
                  console.log(`Найден ID в поле "${field}": ${studentId}`)
                  break
                }
              }

              // 2. Если ID не найден, используем индекс
              if (studentId === null || studentId === undefined) {
                studentId = index + 1
                console.warn(`ID не найден, используем индекс: ${studentId}`)
              }

              // 3. Извлекаем имя и фамилию
              let firstName = student.firstName || student.name || student.firstname || ''
              let lastName = student.lastName || student.surname || student.lastname || ''

              // 4. Если нет отдельных полей, пробуем извлечь из fullName
              if ((!firstName || !lastName) && student.fullName) {
                const nameParts = student.fullName.split(' ')
                if (nameParts.length >= 2) {
                  lastName = nameParts[0] || ''
                  firstName = nameParts[1] || ''
                }
              }

              // 5. Если все еще нет, используем заглушки
              if (!firstName) firstName = 'Имя'
              if (!lastName) lastName = 'Фамилия'

              const fullName = `${lastName} ${firstName}`.trim()

              console.log(`Обработан студент: ID=${studentId}, Имя=${fullName}`)

              return {
                id: studentId,
                iD_student: studentId,
                firstName: firstName,
                lastName: lastName,
                fullName: fullName,
                email:
                  student.email ||
                  student.userEmail ||
                  `${firstName.toLowerCase()}.${lastName.toLowerCase()}@example.com`,
                allGrades: [],
                averageGrade: null,
                newGrade: '',
                isLoadingGrade: false,
                // Сохраняем ВСЕ оригинальные данные
                _original: student,
              }
            })

          console.log(`Загружено студентов: ${this.students.length}`)

          if (this.students.length === 0) {
            console.warn('В группе нет студентов, используем демо')
            this.students = this.getDemoStudentsForGroup(this.selectedGroupId)
          } else {
            // Выводим первых 3 студентов для проверки
            console.log('Первые 3 студента:', this.students.slice(0, 3))
          }
        } else {
          console.warn('Студенты не найдены или не массив')
          this.students = this.getDemoStudentsForGroup(this.selectedGroupId)
        }
      } catch (error) {
        console.error('Ошибка загрузки студентов:', error)
        console.error('Детали:', error.response?.data || error.message)
        this.students = this.getDemoStudentsForGroup(this.selectedGroupId)
      }
    },
    async onGroupChange() {
      console.log('Выбрана группа:', this.selectedGroupId)

      if (!this.selectedGroupId) {
        this.subjects = []
        this.selectedSubjectId = ''
        return
      }

      try {
        this.loadingSubjects = true
        this.subjects = []
        this.selectedSubjectId = ''

        console.log('Загружаем предметы для группы ID:', this.selectedGroupId)

        // ВАРИАНТ 1: Если есть endpoint для предметов группы
        try {
          // Пробуем endpoint для предметов конкретной группы
          const response = await api.get(`/api/Subjects/by-group/${this.selectedGroupId}`)
          console.log('Предметы группы от API:', response.data)

          if (response.data && Array.isArray(response.data)) {
            this.processSubjects(response.data)
          } else {
            // Если нет специального endpoint'а, используем старый метод
            await this.loadAllSubjects()
          }
        } catch (error) {
          console.log(
            'Специальный endpoint для предметов группы не найден, используем общий список',
          )
          await this.loadAllSubjects()
        }
      } catch (error) {
        console.error('Ошибка загрузки предметов:', error)
        this.subjects = this.getDemoSubjects()

        if (this.subjects.length > 0) {
          this.selectedSubjectId = String(this.subjects[0].id)
        }
      } finally {
        this.loadingSubjects = false
      }
    },

    async loadAllSubjects() {
      try {
        // Получаем все предметы
        const response = await api.get('/api/Subjects')
        console.log('Все предметы от API:', response.data)

        if (response.data && Array.isArray(response.data)) {
          // Пробуем фильтровать по группе, если в предмете есть информация о группах
          this.processSubjects(response.data)
        } else {
          console.warn('Предметы не найдены')
          this.subjects = this.getDemoSubjects()

          if (this.subjects.length > 0) {
            this.selectedSubjectId = String(this.subjects[0].id)
          }
        }
      } catch (error) {
        console.error('Ошибка загрузки всех предметов:', error)
        throw error
      }
    },

    processSubjects(subjectsData) {
      // Фильтруем предметы которые не удалены
      const activeSubjects = subjectsData.filter((subject) => !subject.isDeleted)

      console.log('Активные предметы:', activeSubjects.length)

      // Пробуем найти предметы связанные с выбранной группой
      const groupId = parseInt(this.selectedGroupId)

      // ВАРИАНТ 1: Если у предмета есть поле с группами
      let filteredSubjects = activeSubjects.filter((subject) => {
        // Проверяем разные варианты полей с группами
        const groupFields = [
          'groupId',
          'groupIds',
          'iD_group',
          'iD_groups',
          'groups',
          'groupList',
          'assignedGroups',
        ]

        for (const field of groupFields) {
          if (subject[field] !== undefined) {
            // Если это массив групп
            if (Array.isArray(subject[field])) {
              return (
                subject[field].includes(groupId) ||
                subject[field].includes(String(groupId)) ||
                subject[field].some((g) => g.id === groupId || g.iD_group === groupId)
              )
            }
            // Если это одиночная группа
            else if (typeof subject[field] === 'number' || typeof subject[field] === 'string') {
              const subjectGroupId = parseInt(subject[field])
              return subjectGroupId === groupId
            }
          }
        }

        // Если не нашли поле с группами, показываем все предметы
        return true
      })

      // Если отфильтровали все предметы, показываем первые 5
      if (filteredSubjects.length === 0) {
        console.log('Не найдено предметов для группы, показываем первые 5 активных предметов')
        filteredSubjects = activeSubjects.slice(0, 5)
      }

      // Обрабатываем предметы
      this.subjects = filteredSubjects.map((subject, index) => {
        console.log(`Предмет ${index}:`, subject)
        console.log('Поля предмета:', Object.keys(subject))

        // Ищем ID предмета разными способами
        let subjectId = null
        const possibleIdFields = ['iD', 'ID', 'id', 'subjectId', 'iD_subject']

        for (const field of possibleIdFields) {
          if (subject[field] !== undefined && subject[field] !== null) {
            subjectId = subject[field]
            console.log(`Найден ID предмета в поле "${field}": ${subjectId}`)
            break
          }
        }

        // Если ID не найден, используем индекс
        if (subjectId === null || subjectId === undefined) {
          subjectId = index + 1
          console.warn(`ID предмета не найден, используем индекс: ${subjectId}`)
        }

        // Получаем название предмета
        const subjectName =
          subject.name || subject.subjectName || subject.fullName || `Предмет ${subjectId}`

        console.log(`Обработан предмет: ID=${subjectId}, Название=${subjectName}`)

        return {
          id: subjectId,
          name: subjectName,
          subjectName: subjectName,
          description: subject.description || '',
          _original: subject,
        }
      })

      console.log(`Обработано предметов: ${this.subjects.length}`)
      console.log('Предметы:', this.subjects)

      // Автовыбор первого предмета
      if (this.subjects.length > 0) {
        this.selectedSubjectId = String(this.subjects[0].id)
        console.log('Автовыбран предмет ID:', this.selectedSubjectId)
      } else {
        console.log('Нет предметов для выбранной группы')
      }
    },
    async openJournal() {
      if (!this.selectedSubjectId || !this.selectedGroupId) {
        alert('Пожалуйста, выберите группу и предмет')
        return
      }

      try {
        console.log('Открываем журнал:', {
          groupId: this.selectedGroupId,
          subjectId: this.selectedSubjectId,
        })

        this.loadingStudents = true
        this.journalView = true

        await this.loadStudentsForGroup()

        // Загружаем оценки для студентов
        await this.loadAllGrades()

        console.log('Журнал успешно открыт, студентов:', this.students.length)
      } catch (error) {
        console.error('Ошибка открытия журнала:', error)
        alert('Не удалось загрузить данные журнала')
        // В случае ошибки можно показать демо-данные
        this.students = this.getDemoStudents()
        await this.loadAllGrades()
      } finally {
        this.loadingStudents = false
      }
    },

    async loadAllGrades() {
      try {
        if (!this.students || this.students.length === 0 || !this.selectedSubjectId) {
          return
        }

        console.log(`Загружаем оценки для ${this.students.length} студентов`)

        const selectedSubjectIdStr = String(this.selectedSubjectId)

        // Проходим по студентам
        for (const student of this.students) {
          try {
            // ВАЖНО: Используем правильный ID студента
            let studentId = student.iD_student || student.id || student.iD

            // Если у нас демо-студент с ID типа "student_9", извлекаем число
            if (typeof studentId === 'string' && studentId.startsWith('student_')) {
              const match = studentId.match(/student_(\d+)/)
              if (match) {
                studentId = parseInt(match[1])
              }
            }

            // Также проверяем оригинальные данные
            if (!studentId && student._original) {
              studentId =
                student._original.iD || student._original.id || student._original.studentId
            }

            if (!studentId) {
              console.warn(`У студента ${student.fullName} нет числового ID:`, student)
              student.allGrades = []
              student.averageGrade = null
              continue
            }

            console.log(`Загружаем оценки для студента ID: ${studentId} (${student.fullName})`)

            // Делаем запрос с ЧИСЛОВЫМ ID
            const response = await api.get(`/api/Grades/student/${studentId}`)

            if (response.data && Array.isArray(response.data)) {
              // Фильтруем по предмету
              const filteredGrades = response.data
                .filter((grade) => {
                  const gradeSubjectId = String(grade.subjectId || grade.iD_subject)
                  return gradeSubjectId === selectedSubjectIdStr
                })
                .map((grade) => ({
                  id: grade.iD_grade || grade.id,
                  score: grade.score,
                  dateAssigned: grade.dateAssigned,
                  subjectId: grade.subjectId,
                  subjectName: grade.subjectName,
                  createdBy: grade.createdBy,
                  createdAt: grade.createdAt,
                  teacherId: grade.teacherId,
                  studentId: grade.studentId,
                }))

              student.allGrades = filteredGrades

              // Рассчитываем средний балл
              if (filteredGrades.length > 0) {
                const sum = filteredGrades.reduce((total, grade) => {
                  const score = parseFloat(grade.score)
                  return total + (isNaN(score) ? 0 : score)
                }, 0)
                student.averageGrade = sum / filteredGrades.length
              } else {
                student.averageGrade = null
              }

              console.log(`✓ ${student.fullName}: ${filteredGrades.length} оценок по предмету`)
            } else {
              student.allGrades = []
              student.averageGrade = null
              console.log(`✓ ${student.fullName}: нет оценок`)
            }
          } catch (error) {
            console.error(`✗ Ошибка для ${student.fullName}:`, error.message)
            console.error('Детали ошибки:', {
              studentId: student.id,
              iD_student: student.iD_student,
              _original: student._original,
            })

            // В случае ошибки оставляем пустой массив
            student.allGrades = []
            student.averageGrade = null
          }
        }

        console.log('Загрузка оценок завершена')
      } catch (error) {
        console.error('Общая ошибка загрузки оценок:', error)
        await this.loadDemoGrades()
      }
    },
    // Открытие формы редактирования оценки
    editGrade(student, grade) {
      this.editingStudent = student
      this.editingGrade = { ...grade }
      this.showEditModal = true
    },

    // Закрытие формы редактирования
    closeEditModal() {
      this.showEditModal = false
      this.editingStudent = null
      this.editingGrade = null
    },

    // Обновление оценки
    async updateGrade() {
      if (!this.editingGrade || !this.editingStudent) {
        return
      }

      try {
        // Получаем оригинальную оценку
        const originalGrade = this.editingStudent.allGrades.find(
          (g) => g.id === this.editingGrade.id,
        )

        if (!originalGrade) {
          throw new Error('Оценка не найдена')
        }

        // ВАЖНО: Согласно Swagger, для PUT /api/Grades/{id} нужно отправлять ТОЛЬКО эти поля
        // При этом iD_grade указывается в URL, а не в теле запроса!
        const gradeData = {
          iD_student: parseInt(
            originalGrade.iD_student ||
              originalGrade.studentId ||
              this.editingStudent.iD_student ||
              this.editingStudent.id,
          ),
          iD_subject: parseInt(
            originalGrade.iD_subject || originalGrade.subjectId || this.selectedSubjectId,
          ),
          iD_teacher: parseInt(originalGrade.iD_teacher || originalGrade.teacherId),
          score: parseInt(this.editingGrade.score),
          dateAssigned: originalGrade.dateAssigned || new Date().toISOString(),
        }

        console.log('📤 Отправка PUT запроса:', {
          url: `/api/Grades/${this.editingGrade.id}`,
          data: gradeData,
          gradeIdInUrl: this.editingGrade.id,
          gradeIdInBody: gradeData.iD_grade, // должно быть undefined
        })

        // Проверяем, что все поля есть и корректны
        const requiredFields = ['iD_student', 'iD_subject', 'iD_teacher', 'score', 'dateAssigned']
        const missingFields = requiredFields.filter(
          (field) => !gradeData[field] && gradeData[field] !== 0,
        )

        if (missingFields.length > 0) {
          throw new Error(`Отсутствуют обязательные поля: ${missingFields.join(', ')}`)
        }

        console.log('✅ Все поля заполнены:', gradeData)

        // Отправляем PUT запрос
        const response = await api.put(`/api/Grades/${this.editingGrade.id}`, gradeData)

        console.log('✅ Ответ от сервера:', response.data)

        // Обновляем локальную копию
        const gradeIndex = this.editingStudent.allGrades.findIndex(
          (g) => g.id === this.editingGrade.id,
        )

        if (gradeIndex !== -1) {
          this.editingStudent.allGrades[gradeIndex] = {
            ...this.editingStudent.allGrades[gradeIndex],
            score: parseInt(this.editingGrade.score),
            dateAssigned: new Date().toISOString(),
          }

          // Пересчитываем средний балл
          if (this.editingStudent.allGrades.length > 0) {
            const sum = this.editingStudent.allGrades.reduce(
              (total, grade) => total + (parseInt(grade.score) || 0),
              0,
            )
            this.editingStudent.averageGrade = sum / this.editingStudent.allGrades.length
          }

          // Обновляем историю
          if (this.showGradeHistory && this.selectedStudent?.id === this.editingStudent.id) {
            this.gradeHistory = [...this.editingStudent.allGrades]
          }

          alert(`✅ Оценка успешно изменена на ${this.editingGrade.score}`)
          this.closeEditModal()
        }
      } catch (error) {
        console.error('❌ Ошибка обновления:', error)
        console.error('📊 Данные запроса:', error.config?.data)
        console.error('🔍 Ответ сервера:', error.response?.data)

        // Показываем детали валидации
        if (error.response?.data?.errors) {
          console.error('🛑 Валидационные ошибки:')
          Object.entries(error.response.data.errors).forEach(([field, messages]) => {
            console.error(`  ${field}:`, messages)
          })

          // Формируем понятное сообщение об ошибке
          const validationMessages = []
          Object.entries(error.response.data.errors).forEach(([field, messages]) => {
            if (Array.isArray(messages)) {
              messages.forEach((msg) => validationMessages.push(`${field}: ${msg}`))
            }
          })

          alert(`Ошибки валидации:\n${validationMessages.join('\n')}`)
        } else {
          alert(`Ошибка: ${error.response?.data?.title || error.message}`)
        }
      }
    },
    async saveGrade(student) {
      if (!student.newGrade) {
        alert('Выберите оценку для сохранения')
        return
      }

      try {
        student.isLoadingGrade = true
        this.savingGradeId = student.id

        // Получаем ID студента
        const studentId = parseInt(student.iD_student || student.id)
        if (!studentId || isNaN(studentId)) {
          throw new Error(`Неверный ID студента: ${student.iD_student || student.id}`)
        }

        // Получаем ID предмета
        const subjectId = parseInt(this.selectedSubjectId)
        if (!subjectId || isNaN(subjectId)) {
          throw new Error(`Неверный ID предмета: ${this.selectedSubjectId}`)
        }

        // ПОЛУЧАЕМ teacherId КАК В МЕТОДЕ РЕДАКТИРОВАНИЯ:
        let teacherId = null

        // 1. Сначала пробуем получить из существующих оценок студента (если есть)
        if (student.allGrades && student.allGrades.length > 0) {
          // Берем teacherId из первой оценки
          const existingGrade = student.allGrades[0]
          teacherId = existingGrade.iD_teacher || existingGrade.teacherId

          if (teacherId) {
            teacherId = parseInt(teacherId)
            console.log(`👨‍🏫 Используем teacherId из существующей оценки: ${teacherId}`)
          }
        }

        // 2. Если не нашли, используем данные из localStorage (как в editGrade)
        if (!teacherId || isNaN(teacherId)) {
          const userData = JSON.parse(localStorage.getItem('userData') || '{}')
          teacherId = userData.iD_teacher || userData.teacherId || userData.id

          if (teacherId) {
            teacherId = parseInt(teacherId)
            console.log(`👨‍🏫 Используем teacherId из userData: ${teacherId}`)
          }
        }

        // 3. Если все еще нет, используем teacherId из метода editGrade (1009)
        if (!teacherId || isNaN(teacherId)) {
          teacherId = 1009 // Тот же teacherId, что используется в editGrade
          console.warn(`⚠️ Используем дефолтный teacherId: ${teacherId}`)
        }

        // Правильный формат даты
        const now = new Date()
        const isoString = now.toISOString()
        const formattedDate = isoString.replace(/(\.\d{3})\d+Z$/, '$1Z')

        console.log('📤 Данные для создания оценки:', {
          iD_student: studentId,
          iD_subject: subjectId,
          iD_teacher: teacherId,
          score: parseInt(student.newGrade),
          dateAssigned: formattedDate,
        })

        // Отправляем POST запрос (без createDto - как в редактировании)
        const gradeData = {
          iD_student: studentId,
          iD_subject: subjectId,
          iD_teacher: teacherId,
          score: parseInt(student.newGrade),
          dateAssigned: formattedDate,
        }

        const response = await api.post('/api/Grades', gradeData)

        console.log('✅ Ответ от сервера:', response.data)

        // Добавляем новую оценку в локальные данные
        const newGrade = {
          id: response.data.iD_grade || response.data.id || `new_${Date.now()}`,
          iD_grade: response.data.iD_grade,
          iD_student: studentId,
          iD_subject: subjectId,
          iD_teacher: teacherId,
          score: parseInt(student.newGrade),
          dateAssigned: formattedDate,
          studentName: student.fullName,
          subjectName: this.getSelectedSubjectName(),
          // Копируем остальные поля
          ...response.data,
        }

        student.allGrades.push(newGrade)

        // Пересчитываем средний балл
        if (student.allGrades.length > 0) {
          const sum = student.allGrades.reduce((total, grade) => {
            return total + (parseInt(grade.score) || 0)
          }, 0)
          student.averageGrade = sum / student.allGrades.length
        }

        // Сбрасываем поле ввода
        student.newGrade = ''

        alert(`✅ Оценка ${newGrade.score} успешно сохранена для ${student.fullName}`)
      } catch (error) {
        console.error('❌ Ошибка сохранения оценки:', error)
        console.error('📋 Ответ сервера:', error.response?.data)

        // Показываем детали валидации
        if (error.response?.data?.errors) {
          console.error('🛑 Валидационные ошибки:')
          Object.entries(error.response.data.errors).forEach(([field, messages]) => {
            console.error(`  ${field}:`, messages)
          })

          const validationMessages = []
          Object.entries(error.response.data.errors).forEach(([field, messages]) => {
            if (Array.isArray(messages)) {
              messages.forEach((msg) => validationMessages.push(`${field}: ${msg}`))
            }
          })

          alert(`Ошибки валидации:\n${validationMessages.join('\n')}`)
        } else {
          alert(`Ошибка сохранения: ${error.response?.data?.title || error.message}`)
        }
      } finally {
        student.isLoadingGrade = false
        this.savingGradeId = null
      }
    },
    async deleteGrade(gradeId, student, event) {
      // Останавливаем всплытие события, если оно было передано
      if (event) {
        event.stopPropagation()
      }

      if (!confirm('Вы уверены, что хотите удалить эту оценку?')) {
        return
      }

      try {
        console.log('🗑️ Начинаем удаление оценки ID:', gradeId)
        console.log('👨‍🎓 Студент:', student.fullName)

        let response
        let deletedSuccessfully = false

        // ВАЖНО: Ваш API имеет endpoint для мягкого удаления: DELETE /api/Grades/soft/{id}
        // Пробуем мягкое удаление
        try {
          console.log('🔄 Пробуем мягкое удаление...')
          response = await api.delete(`/api/Grades/soft/${gradeId}`)
          console.log('✅ Мягкое удаление успешно:', response?.data || 'без данных в ответе')
          deletedSuccessfully = true
        } catch (softDeleteError) {
          console.warn('⚠️ Мягкое удаление не сработало:', softDeleteError.message)

          // Пробуем обычное удаление как запасной вариант
          try {
            console.log('🔄 Пробуем обычное удаление...')
            response = await api.delete(`/api/Grades/${gradeId}`)
            console.log('✅ Обычное удаление успешно:', response?.data || 'без данных в ответе')
            deletedSuccessfully = true
          } catch (hardDeleteError) {
            console.error('❌ Оба метода удаления не сработали:', hardDeleteError.message)
            throw hardDeleteError
          }
        }

        if (deletedSuccessfully) {
          // Удаляем оценку из локальных данных
          const initialLength = student.allGrades.length
          student.allGrades = student.allGrades.filter((grade) => {
            // Сравниваем как числа, так как gradeId может прийти строкой
            return parseInt(grade.id) !== parseInt(gradeId)
          })

          console.log(
            `📊 Локальное удаление: было ${initialLength} оценок, стало ${student.allGrades.length}`,
          )

          // Пересчитываем средний балл
          if (student.allGrades.length > 0) {
            const sum = student.allGrades.reduce((total, grade) => {
              return total + (parseInt(grade.score) || 0)
            }, 0)
            student.averageGrade = sum / student.allGrades.length
          } else {
            student.averageGrade = null
          }

          // Обновляем историю, если она открыта
          if (this.showGradeHistory && this.selectedStudent?.id === student.id) {
            this.gradeHistory = [...student.allGrades]
          }

          alert('✅ Оценка успешно удалена')
        }
      } catch (error) {
        console.error('❌ Ошибка удаления оценки:', error)
        console.error('🔍 Полная ошибка:', error)

        // Формируем понятное сообщение об ошибке
        let errorMessage = 'Неизвестная ошибка при удалении'

        if (error.response) {
          // Сервер ответил с ошибкой
          const status = error.response.status
          const data = error.response.data

          console.error('📊 Статус ответа:', status)
          console.error('📦 Данные ответа:', data)

          if (status === 404) {
            errorMessage = 'Оценка не найдена (возможно, уже удалена)'
          } else if (status === 403) {
            errorMessage = 'Нет прав для удаления этой оценки'
          } else if (status === 400) {
            errorMessage = 'Некорректный запрос'
            if (typeof data === 'object' && data.errors) {
              errorMessage += ': ' + JSON.stringify(data.errors)
            }
          } else if (typeof data === 'string') {
            errorMessage = data
          } else if (typeof data === 'object' && data.message) {
            errorMessage = data.message
          } else if (typeof data === 'object' && data.title) {
            errorMessage = data.title
          }
        } else if (error.request) {
          // Запрос был сделан, но ответа нет
          console.error('❌ Нет ответа от сервера')
          errorMessage = 'Нет ответа от сервера. Проверьте подключение.'
        } else {
          // Ошибка при настройке запроса
          errorMessage = error.message
        }

        alert(`❌ ${errorMessage}`)

        // Если оценка не найдена на сервере, но есть локально, удаляем ее локально
        if (error.response?.status === 404) {
          console.log('🔄 Удаляем оценку локально, так как ее нет на сервере')
          const initialLength = student.allGrades.length
          student.allGrades = student.allGrades.filter(
            (grade) => parseInt(grade.id) !== parseInt(gradeId),
          )

          if (student.allGrades.length !== initialLength) {
            alert('⚠️ Оценка удалена локально (не найдена на сервере)')

            // Пересчитываем средний
            if (student.allGrades.length > 0) {
              const sum = student.allGrades.reduce((total, grade) => {
                return total + (parseInt(grade.score) || 0)
              }, 0)
              student.averageGrade = sum / student.allGrades.length
            } else {
              student.averageGrade = null
            }
          }
        }
      }
    },

    async openGradeHistory(student) {
      this.selectedStudent = student
      this.showGradeHistory = true
      this.gradeHistory = student.allGrades || []
    },

    closeGradeHistory() {
      this.showGradeHistory = false
      this.gradeHistory = []
      this.selectedStudent = null
    },

    validateGrade(student) {
      if (student.newGrade && !['2', '3', '4', '5'].includes(student.newGrade)) {
        alert('Некорректная оценка. Допустимые значения: 2, 3, 4, 5')
        student.newGrade = ''
      }
    },

    getSelectedGroupName() {
      // Преобразуем selectedGroupId к строке для сравнения
      const searchId = String(this.selectedGroupId)

      // Ищем группу по iD_group
      const group = this.groups.find((g) => {
        // Проверяем разные варианты ID
        const groupId = String(g.id || g.iD_group || g.groupId)
        return groupId === searchId
      })

      console.log('getSelectedGroupName:', {
        searchId,
        foundGroup: group,
        allGroups: this.groups.map((g) => ({ id: g.id, name: g.name })),
      })

      return group ? group.name || group.groupName : 'Неизвестная группа'
    },

    getSelectedSubjectName() {
      console.log('=== getSelectedSubjectName ===')
      console.log(
        'selectedSubjectId:',
        this.selectedSubjectId,
        'type:',
        typeof this.selectedSubjectId,
      )
      console.log(
        'subjects:',
        this.subjects.map((s) => ({ id: s.id, type: typeof s.id, name: s.name })),
      )

      // Преобразуем selectedSubjectId к строке для сравнения
      const searchId = String(this.selectedSubjectId)

      const subject = this.subjects.find(
        (s) => String(s.id) === searchId || String(s.subjectId) === searchId,
      )

      console.log('Found subject:', subject)
      console.log('Subject name:', subject ? subject.name || subject.subjectName : 'Not found')
      console.log('=== /getSelectedSubjectName ===')

      return subject ? subject.name || subject.subjectName : 'Неизвестный предмет'
    },

    getStudentInitials(student) {
      const fullName = this.getStudentFullName(student)
      if (!fullName) return 'С'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
        .substring(0, 2)
    },

    getStudentFullName(student) {
      return student.fullName || `${student.lastName || ''} ${student.firstName || ''}`.trim()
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

    getAverageGradeClass(average) {
      if (!average) return ''
      if (average >= 4.5) return 'average-excellent'
      if (average >= 4.0) return 'average-good'
      if (average >= 3.0) return 'average-satisfactory'
      return 'average-unsatisfactory'
    },

    formatDate(dateString) {
      if (!dateString) return '—'
      return new Date(dateString).toLocaleDateString('ru-RU', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
      })
    },

    getInitials(fullName) {
      if (!fullName) return 'АДМ'
      return fullName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
        .substring(0, 3)
    },

    resetSelection() {
      this.selectedGroupId = ''
      this.selectedSubjectId = ''
      this.subjects = []
      this.students = []
      this.journalView = false
    },

    backToSelection() {
      this.journalView = false
    },

    refreshData() {
      // При обновлении данных не пересоздаем оценки, а просто пересчитываем средние
      this.loadAllGroups()
      if (this.selectedGroupId) {
        this.onGroupChange()
      }
      if (this.journalView) {
        // При обновлении просто пересчитываем средние баллы, не меняя сами оценки
        this.students.forEach((student) => {
          if (student.allGrades && student.allGrades.length > 0) {
            const sum = student.allGrades.reduce((total, grade) => total + grade.score, 0)
            student.averageGrade = sum / student.allGrades.length
          }
        })
      }
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      this.$router.push('/login')
    },

    getDemoGroups() {
      return [
        { id: 1, name: '1БАСУ1', groupName: '1БАСУ1', description: 'Бакалавриат управления' },
        { id: 2, name: '2ИТП2', groupName: '2ИТП2', description: 'Информационные технологии' },
        { id: 3, name: '3ЭКН3', groupName: '3ЭКН3', description: 'Экономический факультет' },
        { id: 4, name: '4ЮРД4', groupName: '4ЮРД4', description: 'Юридический факультет' },
        { id: 5, name: '5МЕД5', groupName: '5МЕД5', description: 'Медицинский факультет' },
      ]
    },

    getDemoSubjects() {
      return [
        { id: 1, name: 'Математика', subjectName: 'Математика' },
        { id: 2, name: 'Программирование', subjectName: 'Программирование' },
        { id: 3, name: 'Базы данных', subjectName: 'Базы данных' },
        { id: 4, name: 'Английский язык', subjectName: 'Английский язык' },
        { id: 5, name: 'Физика', subjectName: 'Физика' },
      ]
    },

    getDemoStudents() {
      const firstNames = ['Иван', 'Мария', 'Алексей', 'Елена', 'Дмитрий', 'Ольга', 'Сергей', 'Анна']
      const lastNames = [
        'Иванов',
        'Петрова',
        'Сидоров',
        'Кузнецова',
        'Смирнов',
        'Васильева',
        'Попов',
        'Морозова',
      ]

      return Array.from({ length: 8 }, (_, index) => {
        const firstName = firstNames[index % firstNames.length]
        const lastName = lastNames[index % lastNames.length]

        return {
          id: index + 1,
          iD_student: 100 + index,
          firstName: firstName,
          lastName: lastName,
          fullName: `${lastName} ${firstName}`,
          email: `${firstName.toLowerCase()}.${lastName.toLowerCase()}@example.com`,
          allGrades: [],
          averageGrade: null,
          newGrade: '',
          isLoadingGrade: false,
        }
      })
    },
  },
}
</script>

<style scoped>
.admin-grades {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
}

/* Стили бокового меню */
.sidebar {
  width: 280px;
  background: linear-gradient(135deg, #2d3748 0%, #4a5568 100%);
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
  border-left-color: #667eea;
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
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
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
  align-items: center;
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

.header-right {
  display: flex;
  align-items: center;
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

/* Контент */
.content {
  padding: 2rem;
  flex: 1;
}

/* Выбор группы и предмета */
.selection-section {
  max-width: 800px;
  margin: 0 auto;
  width: 100%;
}

.selection-card {
  background: white;
  border-radius: 12px;
  padding: 2rem;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.08);
}

.selection-card h2 {
  margin-bottom: 2rem;
  text-align: center;
  color: #1a202c;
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
  opacity: 0.7;
}

.loading-small {
  margin-top: 0.5rem;
  color: #718096;
  font-size: 0.875rem;
  font-style: italic;
}

.selection-info {
  background: #f8fafc;
  border-radius: 8px;
  padding: 1rem;
  margin: 1.5rem 0;
  border: 1px solid #e2e8f0;
}

.info-row p {
  margin: 0.5rem 0;
  color: #2d3748;
  font-size: 0.95rem;
}

.info-row p strong {
  color: #4a5568;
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
  min-width: 200px;
}

.btn-primary:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

.btn-primary:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  background: #cbd5e0;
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
  min-width: 200px;
}

.btn-secondary:hover {
  background: #f7fafc;
  border-color: #cbd5e0;
}

/* Журнал */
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
  font-size: 1.5rem;
}

.journal-details {
  display: flex;
  flex-wrap: wrap;
  gap: 1.5rem;
}

.journal-details p {
  margin: 0;
  color: #4a5568;
  font-size: 0.95rem;
}

.journal-details p strong {
  color: #2d3748;
}

.journal-actions {
  display: flex;
  gap: 1rem;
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

/* Таблица */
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
  min-width: 1200px;
}

.journal-table th {
  background: #f7fafc;
  padding: 1rem;
  text-align: left;
  font-weight: 600;
  color: #4a5568;
  border-bottom: 2px solid #e2e8f0;
  white-space: nowrap;
}

.journal-table td {
  padding: 1rem;
  border-bottom: 1px solid #edf2f7;
  vertical-align: middle;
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
  flex-shrink: 0;
}

.student-name {
  font-weight: 500;
  color: #2d3748;
  min-width: 150px;
}

.student-id {
  font-family: 'Courier New', monospace;
  background: #f1f5f9;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
  font-size: 0.875rem;
  color: #4a5568;
}

.all-grades {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  align-items: center;
  min-width: 200px;
}

.grade-badge {
  position: relative;
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-weight: 600;
  font-size: 0.875rem;
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
  transition: all 0.2s;
}

.grade-badge:hover {
  transform: translateY(-1px);
}

.grade-delete-btn {
  background: rgba(239, 68, 68, 0.2);
  border: none;
  color: #ef4444;
  border-radius: 50%;
  width: 18px;
  height: 18px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  cursor: pointer;
  padding: 0;
  line-height: 1;
  margin-left: 0.25rem;
  transition: all 0.2s;
}

.grade-delete-btn:hover {
  background: rgba(239, 68, 68, 0.3);
  transform: scale(1.1);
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

.no-grades {
  color: #94a3b8;
  font-style: italic;
  font-size: 0.875rem;
}

.average-grade {
  font-weight: 700;
  padding: 0.5rem 1rem;
  border-radius: 20px;
  font-size: 0.875rem;
  display: inline-block;
  min-width: 60px;
  text-align: center;
}

.average-excellent {
  background: #d1fae5;
  color: #065f46;
}

.average-good {
  background: #dbeafe;
  color: #1e40af;
}

.average-satisfactory {
  background: #fef3c7;
  color: #92400e;
}

.average-unsatisfactory {
  background: #fee2e2;
  color: #991b1b;
}

.new-grade-controls {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  min-width: 200px;
}

.grade-select,
.grade-type-select {
  padding: 0.5rem;
  border: 2px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.875rem;
  background-color: white;
}

.grade-select:focus,
.grade-type-select:focus {
  outline: none;
  border-color: #667eea;
}

.action-buttons {
  display: flex;
  gap: 0.5rem;
  min-width: 180px;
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
  min-width: 100px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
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
  padding: 0.5rem;
  background: #8b5cf6;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 600;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s;
  width: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.btn-history:hover {
  background: #7c3aed;
  transform: translateY(-1px);
}
/* Иконка карандаша для редактирования оценки */
.pencil-icon {
  width: 16px;
  height: 16px;
  object-fit: contain;
  opacity: 0.7;
  transition: all 0.2s ease;
}

.grade-edit-btn:hover .pencil-icon {
  opacity: 1;
  transform: scale(1.1);
}

.grade-edit-btn {
  background: rgba(59, 130, 246, 0.2);
  border: none;
  color: #3b82f6;
  border-radius: 4px;
  width: 24px;
  height: 24px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  cursor: pointer;
  padding: 0;
  line-height: 1;
  margin-left: 0.25rem;
  transition: all 0.2s;
}

.grade-edit-btn:hover {
  background: rgba(59, 130, 246, 0.3);
  transform: scale(1.05);
}

/* Статистика */
.journal-stats {
  background: white;
  border-radius: 12px;
  padding: 2rem;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
}

.journal-stats h3 {
  margin: 0 0 1.5rem 0;
  color: #1a202c;
  font-size: 1.25rem;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
  gap: 1rem;
}

.stat-card {
  background: #f8fafc;
  border-radius: 8px;
  padding: 1.5rem;
  text-align: center;
  border: 1px solid #e2e8f0;
  transition: all 0.2s;
}

.stat-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.stat-value {
  font-size: 2rem;
  font-weight: 700;
  color: #667eea;
  margin-bottom: 0.5rem;
}

.stat-label {
  color: #718096;
  font-size: 0.875rem;
}

/* Загрузка */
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
  font-size: 1rem;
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
  padding: 1rem;
}

.modal-content {
  background: white;
  border-radius: 12px;
  width: 90%;
  max-width: 900px;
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
  font-size: 1.25rem;
}

.modal-close {
  background: none;
  border: none;
  font-size: 2rem;
  color: #718096;
  cursor: pointer;
  padding: 0;
  line-height: 1;
  transition: color 0.2s;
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
  vertical-align: middle;
}

.btn-delete {
  padding: 0.25rem 0.75rem;
  background: #fee2e2;
  color: #991b1b;
  border: none;
  border-radius: 4px;
  font-size: 0.75rem;
  cursor: pointer;
  transition: all 0.2s;
  display: flex;
  align-items: center;
  gap: 0.25rem;
}

.btn-delete:hover {
  background: #fecaca;
}

/* Адаптивность */
@media (max-width: 768px) {
  .admin-grades {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .content {
    padding: 1rem;
  }

  .journal-header {
    flex-direction: column;
    gap: 1rem;
  }

  .journal-actions {
    flex-direction: column;
    width: 100%;
  }

  .action-buttons {
    flex-direction: column;
    width: 100%;
  }

  .btn-primary,
  .btn-secondary {
    width: 100%;
  }

  .new-grade-controls {
    min-width: auto;
  }
}
</style>
