<template>
  <div class="admin-dashboard">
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
              <img src="@/icons/icons8-главная-страница-48.png" alt="Статистика" class="icon-img" />
            </span>
            <span class="menu-text">Статистика</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/users" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img
                src="@/icons/icons8-группа-пользователей-2-32.png"
                alt="Пользователи"
                class="icon-img"
              />
            </span>
            <span class="menu-text">Пользователи</span>
          </router-link>
        </li>
        <li>
          <router-link to="/admin/groups" class="menu-item" active-class="active">
            <span class="menu-icon">
              <img src="@/icons/icons8-graduation-cap-48.png" alt="Группы" class="icon-img" />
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
      <!-- Хлебные крошки -->
      <div class="breadcrumbs">
        <router-link to="/admin/dashboard">Главная</router-link>
        <span class="separator">/</span>
        <span class="current">Предметы</span>
      </div>

      <!-- Заголовок и кнопки -->
      <div class="page-header">
        <div class="header-left">
          <h1>Управление предметами</h1>
          <p class="subtitle">Все учебные предметы системы</p>
        </div>
        <div class="header-right">
          <div class="header-stats">
            <div class="stat-item">
              <span class="stat-value">{{ subjects.length }}</span>
              <span class="stat-label">Всего предметов</span>
            </div>
          </div>
          <button @click="showAddSubjectModal = true" class="add-subject-btn">
            <span class="btn-icon">+</span>
            Добавить предмет
          </button>
        </div>
      </div>

      <!-- Фильтры и поиск -->
      <div class="filters-section">
        <div class="search-box">
          <input
            type="text"
            v-model="searchQuery"
            placeholder="Поиск по названию предмета или описанию..."
            class="search-input"
          />
          <span class="search-icon"></span>
        </div>

        <div class="filter-controls">
          <select v-model="selectedFaculty" class="filter-select">
            <option value="all">Все факультеты</option>
            <option
              v-for="faculty in faculties"
              :key="faculty.iD_faculty || faculty.id"
              :value="faculty.iD_faculty || faculty.id"
            >
              {{ faculty.name }}
            </option>
          </select>

          <button @click="resetFilters" class="reset-btn">Сбросить фильтры</button>
        </div>
      </div>

      <!-- Таблица предметов -->
      <div class="subjects-table-container">
        <div class="table-responsive">
          <table class="subjects-table">
            <thead>
              <tr>
                <th>Название предмета</th>

                <th>Факультет</th>

                <th>Курс</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="subject in filteredSubjects" :key="getSubjectId(subject)">
                <td>
                  <div class="subject-info">
                    <div class="subject-icon">
                      <span class="menu-icon">
                        <img src="@/icons/icons8-книги-32.png" alt="Предметы" class="icon-img" />
                      </span>
                    </div>
                    <div class="subject-details">
                      <span class="subject-name">{{ subject.name || subject.subjectName }}</span>
                    </div>
                  </div>
                </td>

                <td>
                  <span class="faculty-badge">{{ subject.facultyName || 'Не указан' }}</span>
                </td>

                <td>
                  <span class="course-badge">{{ subject.courseNumber || '1' }} курс</span>
                </td>

                <td>
                  <div class="action-buttons">
                    <button
                      @click="editSubject(subject)"
                      class="action-btn edit"
                      title="Редактировать"
                    >
                      <span class="logo-icon">
                        <img src="@/icons/icons8-карандаш-24.png" class="icon-png" />
                      </span>
                    </button>
                    <button
                      @click="confirmDelete(subject)"
                      class="action-btn delete"
                      title="Удалить"
                    >
                      <span class="logo-icon">
                        <img src="@/icons/icons8-мусорка-24.png" class="icon-png" />
                      </span>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Сообщение если нет данных -->
        <div v-if="filteredSubjects.length === 0" class="no-data">
          <div class="no-data-icon">📚</div>
          <h3>Предметы не найдены</h3>
          <p>Попробуйте изменить параметры поиска или фильтры</p>
        </div>
      </div>

      <!-- Пагинация -->
      <div class="pagination">
        <button @click="prevPage" :disabled="currentPage === 1" class="page-btn prev">
          ← Назад
        </button>

        <div class="page-numbers">
          <span
            v-for="page in visiblePages"
            :key="page"
            @click="goToPage(page)"
            :class="['page-number', { active: currentPage === page }]"
          >
            {{ page }}
          </span>
          <span v-if="showEllipsis" class="ellipsis">...</span>
        </div>

        <button @click="nextPage" :disabled="currentPage === totalPages" class="page-btn next">
          Вперед →
        </button>
      </div>

      <!-- Модальное окно добавления предмета -->
      <div v-if="showAddSubjectModal" class="modal-overlay" @click="showAddSubjectModal = false">
        <div class="modal-content" @click.stop>
          <div class="modal-header">
            <h2>Добавить новый предмет</h2>
            <button @click="showAddSubjectModal = false" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div class="form-group">
              <label>Название предмета *</label>
              <input
                v-model="newSubject.name"
                type="text"
                placeholder="Например: Математический анализ"
                class="form-input"
              />
            </div>

            <div class="form-row">
              <div class="form-group">
                <label>Группа *</label>
                <select v-model="newSubject.groupId" class="form-select">
                  <option value="">Выберите группу</option>
                  <option
                    v-for="group in groups"
                    :key="getGroupId(group)"
                    :value="getGroupId(group)"
                  >
                    {{ group.name || group.groupName }}
                    ({{ group.facultyName || 'Факультет не указан' }} -
                    {{ group.courseNumber || '1' }} курс)
                  </option>
                </select>
                <small v-if="loadingGroups">Загрузка групп...</small>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button @click="showAddSubjectModal = false" class="modal-btn cancel">Отмена</button>
            <button @click="addNewSubject" class="modal-btn save">Сохранить</button>
          </div>
        </div>
      </div>

      <!-- Модальное окно редактирования предмета -->
      <div v-if="editingSubject" class="modal-overlay" @click="cancelEdit">
        <div class="modal-content" @click.stop>
          <div class="modal-header">
            <h2>Редактировать предмет</h2>
            <button @click="cancelEdit" class="modal-close">×</button>
          </div>
          <div class="modal-body">
            <div class="form-group">
              <label>Название предмета *</label>
              <input
                v-model="editingSubject.name"
                type="text"
                placeholder="Введите название предмета"
                class="form-input"
              />
            </div>

            <div class="form-group">
              <label>Группа *</label>
              <select v-model="editingSubject.groupId" class="form-select" @change="onGroupChange">
                <option value="">Выберите группу</option>
                <option v-for="group in groups" :key="getGroupId(group)" :value="getGroupId(group)">
                  {{ group.name || group.groupName }}
                  ({{ group.facultyName || 'Факультет не указан' }} -
                  {{ group.courseNumber || '1' }} курс)
                </option>
              </select>
            </div>

            <div class="form-row" v-if="editingSubject.facultyName || editingSubject.courseNumber">
              <div class="form-group">
                <label>Факультет:</label>
                <input
                  :value="editingSubject.facultyName || 'Не указан'"
                  type="text"
                  disabled
                  class="form-input disabled"
                />
              </div>
              <div class="form-group">
                <label>Курс:</label>
                <input
                  :value="
                    editingSubject.courseNumber
                      ? editingSubject.courseNumber + ' курс'
                      : 'Не указан'
                  "
                  type="text"
                  disabled
                  class="form-input disabled"
                />
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button @click="cancelEdit" class="modal-btn cancel">Отмена</button>
            <button @click="saveEdit" class="modal-btn save">Сохранить изменения</button>
          </div>
        </div>
      </div>
      <!-- Уведомления -->
      <div v-if="notification.show" class="notification" :class="notification.type">
        {{ notification.message }}
      </div>
    </main>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'AdminSubjects',
  data() {
    return {
      loading: false,
      adminData: {
        name: 'Администратор Системы',
      },

      // Данные предметов
      subjects: [],

      // Фильтры
      searchQuery: '',
      selectedFaculty: 'all',
      selectedSemester: 'all',

      // Пагинация
      currentPage: 1,
      pageSize: 10,

      // Модальные окна
      showAddSubjectModal: false,
      editingSubject: null,

      // Новый предмет
      newSubject: {
        name: '',
        code: '',
        description: '',
        facultyId: '',
        semester: '1',
        totalHours: 72,
        groupId: '',
      },

      // Уведомления
      notification: {
        show: false,
        message: '',
        type: 'success',
      },

      // Факультеты
      faculties: [],
      loadingFaculties: false,
      groups: [],
      loadingGroups: false,
    }
  },

  computed: {
    filteredSubjects() {
      let filtered = this.subjects

      // Поиск
      if (this.searchQuery) {
        const query = this.searchQuery.toLowerCase()
        filtered = filtered.filter(
          (subject) =>
            (subject.name && subject.name.toLowerCase().includes(query)) ||
            (subject.code && subject.code.toLowerCase().includes(query)) ||
            (subject.description && subject.description.toLowerCase().includes(query)),
        )
      }

      // Фильтр по факультету
      if (this.selectedFaculty !== 'all') {
        filtered = filtered.filter((subject) => subject.facultyId == this.selectedFaculty)
      }

      // Фильтр по семестру
      if (this.selectedSemester !== 'all') {
        filtered = filtered.filter((subject) => subject.semester == this.selectedSemester)
      }

      // Пагинация
      const start = (this.currentPage - 1) * this.pageSize
      const end = start + this.pageSize
      return filtered.slice(start, end)
    },

    availableSemesters() {
      const semesters = new Set()
      this.subjects.forEach((subject) => {
        if (subject.semester) {
          semesters.add(subject.semester)
        }
      })
      return Array.from(semesters).sort((a, b) => a - b)
    },

    uniqueFaculties() {
      const facultyIds = new Set()
      this.subjects.forEach((subject) => {
        if (subject.facultyId) facultyIds.add(subject.facultyId)
      })
      return facultyIds.size
    },

    totalPages() {
      let filtered = this.subjects

      if (this.searchQuery) {
        const query = this.searchQuery.toLowerCase()
        filtered = filtered.filter(
          (subject) =>
            (subject.name && subject.name.toLowerCase().includes(query)) ||
            (subject.code && subject.code.toLowerCase().includes(query)) ||
            (subject.description && subject.description.toLowerCase().includes(query)),
        )
      }

      if (this.selectedFaculty !== 'all') {
        filtered = filtered.filter((subject) => subject.facultyId == this.selectedFaculty)
      }

      if (this.selectedSemester !== 'all') {
        filtered = filtered.filter((subject) => subject.semester == this.selectedSemester)
      }

      return Math.ceil(filtered.length / this.pageSize)
    },

    visiblePages() {
      const pages = []
      const total = this.totalPages
      const current = this.currentPage

      if (total <= 7) {
        for (let i = 1; i <= total; i++) pages.push(i)
      } else {
        if (current <= 4) {
          pages.push(1, 2, 3, 4, 5, '...', total)
        } else if (current >= total - 3) {
          pages.push(1, '...', total - 4, total - 3, total - 2, total - 1, total)
        } else {
          pages.push(1, '...', current - 1, current, current + 1, '...', total)
        }
      }

      return pages.filter((page) => page !== '...')
    },

    showEllipsis() {
      return this.totalPages > 7
    },
  },

  async mounted() {
    console.log('Загружаем данные...')
    await this.loadGroups() // Сначала грузим группы
    console.log('Группы загружены:', this.groups.length)

    await this.loadFaculties() // Загружаем факультеты
    await this.loadCourses()
    await this.loadData()
    this.loadAdminData()
  },

  methods: {
    loadAdminData() {
      const userData = localStorage.getItem('userData')
      if (userData) {
        try {
          this.adminData = JSON.parse(userData)
        } catch (e) {
          console.error('Error parsing user data:', e)
        }
      }
    },
    async loadGroups() {
      try {
        this.loadingGroups = true
        const response = await api.get('/api/Groups')
        this.groups = response.data || []
        console.log('Загружено групп:', this.groups.length)
      } catch (error) {
        console.error('Ошибка загрузки групп:', error)
        this.groups = []
      } finally {
        this.loadingGroups = false
      }
    },

    getGroupId(group) {
      const possibleIds = [
        group.iD_group,
        group.ID_group,
        group.id,
        group.groupId,
        group.GroupId,
        group.GroupID,
      ]

      const foundId = possibleIds.find(
        (id) => id !== undefined && id !== null && id !== '' && !isNaN(Number(id)),
      )

      return foundId
    },
    getCourseIdFromNumber(courseNumber) {
      // Простое преобразование номера курса в ID
      // Можно настроить под вашу систему
      const number = parseInt(courseNumber)
      if (!isNaN(number) && number >= 1 && number <= 4) {
        return number // Или другая логика, если ID курсов не совпадают с номерами
      }
      return 1 // Значение по умолчанию
    },
    async loadFaculties() {
      try {
        this.loadingFaculties = true
        const response = await api.get('/api/Faculties')
        this.faculties = response.data || []
      } catch (error) {
        console.error('Ошибка загрузки факультетов:', error)
        this.faculties = []
      } finally {
        this.loadingFaculties = false
      }
    },
    async loadCourses() {
      try {
        const response = await api.get('/api/Courses')
        this.courses = response.data || []
        console.log('Загружено курсов:', this.courses.length)
      } catch (error) {
        console.error('Ошибка загрузки курсов:', error)
        this.courses = []
      }
    },

    async loadData() {
      try {
        this.loading = true

        // Загружаем все предметы
        const response = await api.get('/api/Subjects')
        this.subjects = response.data || []

        console.log(`Загружено ${this.subjects.length} предметов`)
      } catch (error) {
        console.error('Ошибка загрузки предметов:', error)
        this.showNotification('Ошибка загрузки предметов', 'error')
      } finally {
        this.loading = false
      }
    },

    getSubjectId(subject) {
      const possibleIds = [
        subject.iD_subject,
        subject.ID_subject,
        subject.id,
        subject.subjectId,
        subject.SubjectId,
        subject.SubjectID,
      ]

      const foundId = possibleIds.find(
        (id) => id !== undefined && id !== null && id !== '' && !isNaN(Number(id)),
      )

      return foundId
    },

    getInitials(fullName) {
      if (!fullName) return '??'
      const parts = fullName.split(' ').filter((p) => p.length > 0)
      if (parts.length >= 3) {
        return `${parts[0][0]}${parts[1][0]}${parts[2][0]}`.toUpperCase()
      } else if (parts.length === 2) {
        return `${parts[0][0]}${parts[1][0]}`.toUpperCase()
      }
      return parts[0].substring(0, 2).toUpperCase()
    },

    truncateDescription(description, maxLength = 100) {
      if (!description) return 'Нет описания'
      if (description.length <= maxLength) return description
      return description.substring(0, maxLength) + '...'
    },

    editSubject(subject) {
      // Находим группу предмета, чтобы получить информацию о факультете и курсе
      const group = this.groups.find((g) => this.getGroupId(g) == subject.groupId)

      this.editingSubject = {
        ...subject,
        facultyName: group?.facultyName || subject.facultyName,
        courseNumber: group?.courseNumber || subject.courseNumber,
      }
    },

    onGroupChange(event) {
      const groupId = event.target.value
      const selectedGroup = this.groups.find((g) => this.getGroupId(g) == groupId)

      if (selectedGroup) {
        // Обновляем отображаемые данные
        this.editingSubject.facultyName = selectedGroup.facultyName
        this.editingSubject.courseNumber = selectedGroup.courseNumber

        // Также сохраняем ID для отправки на сервер
        const facultyId = this.extractFacultyId(selectedGroup)
        const courseId = this.extractCourseId(selectedGroup)

        if (facultyId && courseId) {
          this.editingSubject.ID_faculty = facultyId
          this.editingSubject.ID_course = courseId
        }
      }
    },

    async saveEdit() {
      try {
        const subjectId = this.getSubjectId(this.editingSubject)

        if (!subjectId) {
          this.showNotification('Ошибка: не найден ID предмета', 'error')
          return
        }

        // Находим выбранную группу для получения ID факультета и курса
        const selectedGroup = this.groups.find(
          (g) => this.getGroupId(g) == this.editingSubject.groupId,
        )

        if (!selectedGroup) {
          this.showNotification('Выбранная группа не найдена', 'error')
          return
        }

        // Получаем ID факультета и курса из группы
        // Используем вспомогательный метод
        const facultyId = this.extractFacultyId(selectedGroup)
        const courseId = this.extractCourseId(selectedGroup)

        if (!facultyId || !courseId) {
          console.error('Не удалось получить ID факультета или курса:', selectedGroup)
          this.showNotification(
            'Не удалось определить факультет или курс выбранной группы',
            'error',
          )
          return
        }

        // Подготавливаем данные для обновления
        const subjectData = {
          name: this.editingSubject.name,
          code: this.editingSubject.code || null,
          description: this.editingSubject.description || null,
          groupId: this.editingSubject.groupId,
          ID_faculty: facultyId, // ✅ Правильное имя поля
          ID_course: courseId, // ✅ Правильное имя поля
        }

        console.log('Отправляем данные для обновления:', subjectData)

        // Отправляем PUT запрос
        const response = await api.put(`/api/Subjects/${subjectId}`, subjectData)

        // Обновляем локальный массив с учетом новой группы
        const index = this.subjects.findIndex((s) => this.getSubjectId(s) === subjectId)
        if (index !== -1) {
          // Создаем обновленный объект предмета
          const updatedSubject = {
            ...this.editingSubject,
            // Обновляем ID факультета и курса
            ID_faculty: facultyId,
            ID_course: courseId,
            // Обновляем отображаемые названия
            facultyName: selectedGroup.facultyName,
            courseNumber: selectedGroup.courseNumber,
          }
          this.subjects.splice(index, 1, updatedSubject)
        }

        this.showNotification('Предмет успешно обновлен', 'success')
        this.cancelEdit()
      } catch (error) {
        console.error('Ошибка обновления предмета:', error)
        if (error.response) {
          console.error('Ответ сервера:', error.response.data)
        }
        this.showNotification('Ошибка обновления предмета', 'error')
      }
    },

    // Вспомогательные методы для извлечения ID
    extractFacultyId(group) {
      // Пробуем все возможные варианты имен полей
      const possibleFields = [
        'ID_faculty',
        'iD_faculty',
        'facultyId',
        'facultyID',
        'FacultyID',
        'faculty_id',
        'facultyId',
      ]

      for (const field of possibleFields) {
        if (group[field] !== undefined && group[field] !== null && group[field] !== '') {
          return group[field]
        }
      }

      // Если не нашли в полях, пробуем найти факультет по названию
      if (group.facultyName && this.faculties.length > 0) {
        const faculty = this.faculties.find(
          (f) => f.name === group.facultyName || f.Name === group.facultyName,
        )
        if (faculty) {
          return faculty.iD_faculty || faculty.ID_faculty || faculty.id
        }
      }

      return null
    },

    extractCourseId(group) {
      // Пробуем все возможные варианты имен полей
      const possibleFields = [
        'ID_course',
        'iD_course',
        'courseId',
        'courseID',
        'CourseID',
        'course_id',
        'courseId',
      ]

      for (const field of possibleFields) {
        if (group[field] !== undefined && group[field] !== null && group[field] !== '') {
          return group[field]
        }
      }

      // Пробуем преобразовать номер курса
      if (group.courseNumber) {
        const courseNum = parseInt(group.courseNumber)
        if (!isNaN(courseNum)) {
          return courseNum
        }
      }

      return null
    },

    cancelEdit() {
      this.editingSubject = null
    },

    async addNewSubject() {
      try {
        // Проверяем обязательные поля
        if (!this.newSubject.name || !this.newSubject.groupId) {
          this.showNotification(
            'Заполните все обязательные поля: название предмета и группа',
            'error',
          )
          return
        }

        // Находим выбранную группу
        const selectedGroup = this.groups.find((g) => this.getGroupId(g) == this.newSubject.groupId)

        if (!selectedGroup) {
          this.showNotification('Выбранная группа не найдена', 'error')
          return
        }

        console.log('Найдены данные группы:', selectedGroup)

        // Получаем ID факультета и курса
        const facultyId = this.extractFacultyId(selectedGroup)
        const courseId = this.extractCourseId(selectedGroup)

        // Финальная проверка
        if (!facultyId) {
          console.error('Не удалось найти facultyId. Данные группы:', selectedGroup)
          this.showNotification(
            'Не удалось определить факультет. Обратитесь к администратору.',
            'error',
          )
          return
        }

        if (!courseId || isNaN(courseId)) {
          console.error('Не удалось найти courseId. Данные группы:', selectedGroup)
          this.showNotification('Не удалось определить курс. Обратитесь к администратору.', 'error')
          return
        }

        // Подготавливаем данные
        const subjectData = {
          name: this.newSubject.name,
          code: this.newSubject.code || null,
          description: this.newSubject.description || null,
          groupId: this.newSubject.groupId,
          ID_faculty: facultyId,
          ID_course: courseId,
        }

        console.log('Отправляемые данные:', subjectData)

        // Отправляем POST запрос
        const response = await api.post('/api/Subjects', subjectData)

        // Создаем полный объект предмета с данными о факультете и курсе
        const newSubjectWithDetails = {
          ...response.data,
          facultyName: selectedGroup.facultyName, // Добавляем название факультета
          courseNumber: selectedGroup.courseNumber, // Добавляем номер курса
          facultyId: facultyId, // Добавляем ID факультета
          courseId: courseId, // Добавляем ID курса
        }

        console.log('Добавляемый предмет с деталями:', newSubjectWithDetails)

        // Добавляем предмет в список
        this.subjects.unshift(newSubjectWithDetails) // Используем unshift чтобы добавить в начало

        this.showNotification('Предмет успешно добавлен', 'success')
        this.resetNewSubjectForm()
        this.showAddSubjectModal = false
      } catch (error) {
        console.error('Ошибка добавления предмета:', error)
        if (error.response) {
          console.error('Ответ сервера:', error.response.data)
          if (
            error.response.data.includes('ID_faculty') ||
            error.response.data.includes('ID_course')
          ) {
            this.showNotification('Ошибка: неверные данные факультета или курса', 'error')
            return
          }
        }
        this.showNotification('Ошибка добавления предмета', 'error')
      }
    },

    // Добавьте этот метод в methods

    // Добавьте этот метод в methods

    resetNewSubjectForm() {
      this.newSubject = {
        name: '',
        code: '',
        description: '',
        groupId: '',
      }
    },
    getGroupName(groupId) {
      if (!groupId) return 'Не указана'
      const group = this.groups.find((g) => this.getGroupId(g) == groupId)
      return group ? group.name || group.groupName : `ID: ${groupId}`
    },

    async confirmDelete(subject) {
      const subjectName = subject.name || subject.subjectName
      if (confirm(`Вы уверены, что хотите удалить предмет "${subjectName}"?`)) {
        await this.deleteSubject(subject)
      }
    },

    async deleteSubject(subject) {
      try {
        const subjectId = this.getSubjectId(subject)

        if (!subjectId) {
          this.showNotification('Ошибка: не найден ID предмета', 'error')
          return
        }

        // Отправляем запрос на мягкое удаление
        await api.delete(`/api/Subjects/soft/${subjectId}`)

        // Удаляем предмет из списка
        this.subjects = this.subjects.filter((s) => this.getSubjectId(s) !== subjectId)

        this.showNotification(`Предмет "${subject.name || subject.subjectName}" удален`, 'success')
      } catch (error) {
        console.error('Ошибка удаления предмета:', error)
        this.showNotification('Ошибка удаления предмета', 'error')
      }
    },

    resetFilters() {
      this.searchQuery = ''
      this.selectedFaculty = 'all'
      this.selectedSemester = 'all'
      this.currentPage = 1
    },

    prevPage() {
      if (this.currentPage > 1) this.currentPage--
    },

    nextPage() {
      if (this.currentPage < this.totalPages) this.currentPage++
    },

    goToPage(page) {
      this.currentPage = page
    },

    logout() {
      localStorage.removeItem('authToken')
      localStorage.removeItem('userRole')
      localStorage.removeItem('userData')
      this.$router.push('/login')
    },

    showNotification(message, type = 'success') {
      this.notification = {
        show: true,
        message,
        type,
      }

      setTimeout(() => {
        this.notification.show = false
      }, 3000)
    },
  },
}
</script>

<style scoped>
/* Стили бокового меню и основного контента такие же как в Groups.vue */
.admin-dashboard {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
}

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

/* Основной контент */
.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: auto;
  padding: 2rem;
}

.breadcrumbs {
  margin-bottom: 1.5rem;
  font-size: 0.875rem;
  color: #64748b;
}

.breadcrumbs a {
  color: #667eea;
  text-decoration: none;
}

.breadcrumbs a:hover {
  text-decoration: underline;
}

.separator {
  margin: 0 0.5rem;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 2rem;
}

.header-left h1 {
  font-size: 1.75rem;
  font-weight: 700;
  color: #1a202c;
  margin-bottom: 0.5rem;
}

.subtitle {
  color: #64748b;
  margin: 0;
}

.header-right {
  display: flex;
  align-items: center;
  gap: 2rem;
}

.header-stats {
  display: flex;
  gap: 1.5rem;
}

.stat-item {
  text-align: center;
}

.stat-value {
  display: block;
  font-size: 1.5rem;
  font-weight: 700;
  color: #1a202c;
  margin-bottom: 0.25rem;
}

.stat-label {
  display: block;
  font-size: 0.75rem;
  color: #64748b;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.add-subject-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1.5rem;
  background: linear-gradient(135deg, #10b981 0%, #059669 100%);
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.add-subject-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(16, 185, 129, 0.4);
}

.btn-icon {
  font-size: 1.25rem;
}

/* Фильтры и поиск */
.filters-section {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  margin-bottom: 1.5rem;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.search-box {
  position: relative;
  margin-bottom: 1rem;
}

.search-input {
  width: 100%;
  padding: 0.875rem 1rem 0.875rem 3rem;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  font-size: 0.875rem;
  transition: all 0.2s;
}

.search-input:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.search-icon {
  position: absolute;
  left: 1rem;
  top: 50%;
  transform: translateY(-50%);
  color: #94a3b8;
}

.filter-controls {
  display: flex;
  gap: 1rem;
  align-items: center;
}

.filter-select {
  padding: 0.5rem 1rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  background: white;
  color: #1a202c;
  font-size: 0.875rem;
  cursor: pointer;
  min-width: 150px;
}

.reset-btn {
  padding: 0.5rem 1rem;
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  color: #64748b;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s;
}

.reset-btn:hover {
  background: #e2e8f0;
}

/* Таблица предметов */
.subjects-table-container {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  margin-bottom: 1.5rem;
  flex: 1;
}

.table-responsive {
  overflow-x: auto;
  max-height: calc(100vh - 400px);
  overflow-y: auto;
}

.subjects-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 1000px;
}

.subjects-table th {
  background: #f8fafc;
  padding: 1rem;
  text-align: left;
  font-size: 0.75rem;
  font-weight: 600;
  color: #64748b;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  border-bottom: 1px solid #e2e8f0;
  position: sticky;
  top: 0;
  z-index: 10;
}

.subjects-table td {
  padding: 1rem;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
}

.subjects-table tr:hover td {
  background: #f8fafc;
}

.subject-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  min-width: 200px;
}

.subject-icon {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: linear-gradient(135deg, #8b5cf6 0%, #7c3aed 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.25rem;
  color: white;
  flex-shrink: 0;
}

.subject-details {
  display: flex;
  flex-direction: column;
}

.subject-name {
  font-weight: 600;
  color: #1a202c;
  margin-bottom: 0.25rem;
  font-size: 1rem;
}

.subject-code {
  font-size: 0.75rem;
  color: #64748b;
}

.subject-description {
  font-size: 0.875rem;
  color: #64748b;
  max-width: 300px;
  display: inline-block;
}

.faculty-badge {
  padding: 0.375rem 0.75rem;
  background: #dbeafe;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 600;
  color: #1e40af;
  display: inline-block;
  min-width: 80px;
  text-align: center;
}

.semester-badge {
  padding: 0.375rem 0.75rem;
  background: #fef3c7;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 600;
  color: #92400e;
  display: inline-block;
  min-width: 80px;
  text-align: center;
}

.hours-info {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.hours-value {
  font-size: 1.25rem;
  font-weight: 700;
  color: #1a202c;
}

.hours-label {
  font-size: 0.875rem;
  color: #64748b;
}

.action-buttons {
  display: flex;
  gap: 0.5rem;
  min-width: 100px;
}

.action-btn {
  width: 36px;
  height: 36px;
  border: none;
  border-radius: 6px;
  background: #f1f5f9;
  color: #64748b;
  cursor: pointer;
  transition: all 0.2s;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.1rem;
  flex-shrink: 0;
}

.action-btn:hover {
  transform: translateY(-1px);
}

.action-btn.edit:hover {
  background: #dbeafe;
  color: #1e40af;
}

.action-btn.delete:hover {
  background: #fee2e2;
  color: #991b1b;
}

/* Пагинация */
.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 1rem;
  padding: 1.5rem;
  background: white;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.page-btn {
  padding: 0.5rem 1rem;
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  color: #475569;
  cursor: pointer;
  transition: all 0.2s;
}

.page-btn:hover:not(:disabled) {
  background: #e2e8f0;
}

.page-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.page-numbers {
  display: flex;
  gap: 0.5rem;
}

.page-number {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 6px;
  cursor: pointer;
  transition: all 0.2s;
  color: #475569;
  font-size: 0.875rem;
}

.page-number:hover {
  background: #f1f5f9;
}

.page-number.active {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
}

.ellipsis {
  display: flex;
  align-items: center;
  padding: 0 0.5rem;
  color: #94a3b8;
}

/* Модальные окна */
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
  max-width: 600px;
  max-height: 90vh;
  overflow-y: auto;
  box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1);
}

.modal-header {
  padding: 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-header h2 {
  font-size: 1.25rem;
  font-weight: 600;
  color: #1a202c;
  margin: 0;
}

.modal-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: #64748b;
  cursor: pointer;
  padding: 0;
  width: 30px;
  height: 30px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.modal-close:hover {
  color: #1a202c;
}

.modal-body {
  padding: 1.5rem;
}

.form-row {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 1rem;
  margin-bottom: 1rem;
}

.form-group {
  margin-bottom: 1.5rem;
}

.form-group label {
  display: block;
  font-size: 0.875rem;
  font-weight: 500;
  color: #374151;
  margin-bottom: 0.5rem;
}

.form-group input,
.form-group select,
.form-group textarea {
  width: 100%;
  padding: 0.625rem 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 0.375rem;
  font-size: 0.875rem;
  transition: all 0.2s;
}

.form-group textarea {
  resize: vertical;
  min-height: 80px;
}

.form-group input:focus,
.form-group select:focus,
.form-group textarea:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.modal-footer {
  padding: 1.5rem;
  border-top: 1px solid #e2e8f0;
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
}

.modal-btn {
  padding: 0.625rem 1.25rem;
  border-radius: 0.375rem;
  font-size: 0.875rem;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  border: none;
}

.modal-btn.cancel {
  background: #f3f4f6;
  color: #374151;
}

.modal-btn.cancel:hover {
  background: #e5e7eb;
}

.modal-btn.save {
  background: #667eea;
  color: white;
}

.modal-btn.save:hover {
  background: #5a67d8;
}

.no-data {
  text-align: center;
  padding: 4rem 2rem;
  color: #64748b;
}

.no-data-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
  opacity: 0.5;
}

.no-data h3 {
  margin-bottom: 0.5rem;
  color: #475569;
}

/* Уведомления */
.notification {
  position: fixed;
  bottom: 2rem;
  right: 2rem;
  padding: 1rem 1.5rem;
  border-radius: 8px;
  color: white;
  font-weight: 500;
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
  z-index: 1001;
  animation: slideIn 0.3s ease;
}

.notification.success {
  background: #10b981;
}

.notification.error {
  background: #ef4444;
}

@keyframes slideIn {
  from {
    transform: translateX(100%);
    opacity: 0;
  }
  to {
    transform: translateX(0);
    opacity: 1;
  }
}

/* Адаптивность */
@media (max-width: 1200px) {
  .page-header {
    flex-direction: column;
    gap: 1.5rem;
  }

  .header-right {
    width: 100%;
    justify-content: space-between;
  }

  .form-row {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 1024px) {
  .admin-dashboard {
    flex-direction: column;
  }

  .sidebar {
    width: 100%;
    height: auto;
  }

  .main-content {
    padding: 1rem;
  }
}

@media (max-width: 768px) {
  .header-stats {
    display: none;
  }

  .filter-controls {
    flex-direction: column;
    align-items: stretch;
  }

  .filter-select {
    width: 100%;
  }

  .subjects-table {
    font-size: 0.875rem;
  }

  .action-buttons {
    flex-direction: column;
    gap: 0.25rem;
  }

  .action-btn {
    width: 32px;
    height: 32px;
    font-size: 0.875rem;
  }
}
</style>
